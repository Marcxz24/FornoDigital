using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Fidelidade.Comum;

namespace FornoDigitalApplication.Fidelidade.ListarClientesFidelidade
{
    /// <summary>
    /// Campos aceitos para ordenar a listagem de clientes do programa de fidelidade.
    /// </summary>
    public enum OrdenacaoClienteFidelidade
    {
        /// <summary>Saldo de pontos.</summary>
        Saldo = 0,

        /// <summary>Nome do cliente.</summary>
        Nome = 1
    }

    /// <summary>
    /// Consulta uma página de clientes com o saldo de pontos.
    /// </summary>
    /// <param name="Page">Página desejada.</param>
    /// <param name="PageSize">Registros por página.</param>
    /// <param name="Busca">Termo pesquisado no nome; os dígitos também no CPF e no telefone.</param>
    /// <param name="SomenteComSaldo">Mostra apenas clientes com saldo positivo.</param>
    /// <param name="OrdenarPor">Campo de ordenação.</param>
    /// <param name="Direcao">Direção da ordenação.</param>
    public sealed record ListarClientesFidelidadeQuery(
        int Page = ParametrosPaginacao.PaginaPadrao,
        int PageSize = ParametrosPaginacao.TamanhoPaginaPadrao,
        string? Busca = null,
        bool SomenteComSaldo = false,
        OrdenacaoClienteFidelidade OrdenarPor = OrdenacaoClienteFidelidade.Saldo,
        DirecaoOrdenacao Direcao = DirecaoOrdenacao.Desc);

    /// <summary>
    /// Cliente com o saldo de pontos.
    /// </summary>
    public sealed record ClienteFidelidadeItem(
        Guid ClienteId,
        string Nome,
        string? Cpf,
        string? Telefone,
        int SaldoPontos);

    /// <summary>
    /// Executa a listagem de clientes do programa de fidelidade.
    /// </summary>
    public sealed class ListarClientesFidelidadeHandler
    {
        private readonly IFidelidadeConsultaRepository _consultaRepository;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public ListarClientesFidelidadeHandler(IFidelidadeConsultaRepository consultaRepository)
        {
            _consultaRepository = consultaRepository;
        }

        /// <summary>
        /// Valida os parâmetros e retorna a página.
        /// </summary>
        /// <exception cref="ArgumentException">Paginação, ordenação ou busca inválidas.</exception>
        public Task<ResultadoPaginado<ClienteFidelidadeItem>> ListarAsync(
            ListarClientesFidelidadeQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            ParametrosPaginacao.Validar(query.Page, query.PageSize);

            if (!Enum.IsDefined(query.OrdenarPor) || !Enum.IsDefined(query.Direcao))
            {
                throw new ArgumentException("A ordenação informada não é válida.", nameof(query));
            }

            return _consultaRepository.ListarClientesAsync(
                query with { Busca = ParametrosPaginacao.NormalizarBusca(query.Busca) },
                cancellationToken);
        }
    }
}
