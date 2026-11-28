using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Funcionarios.Comum;

namespace FornoDigitalApplication.Funcionarios.ListarFuncionariosPaginado
{
    /// <summary>
    /// Executa a consulta paginada de funcionários.
    /// Valida os parâmetros recebidos e delega a consulta ao repositório de leitura.
    /// </summary>
    public sealed class ListarFuncionariosPaginadoHandler
    {
        private readonly IFuncionarioConsultaRepository _funcionarioConsultaRepository;

        /// <summary>
        /// Inicializa o handler com o repositório de leitura de funcionários.
        /// </summary>
        public ListarFuncionariosPaginadoHandler(IFuncionarioConsultaRepository funcionarioConsultaRepository)
        {
            _funcionarioConsultaRepository = funcionarioConsultaRepository;
        }

        /// <summary>
        /// Retorna a página de funcionários solicitada.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Lançada quando a página, o tamanho da página, o filtro, a ordenação ou a busca são inválidos.
        /// </exception>
        public Task<ResultadoPaginado<FuncionarioDetalhe>> ListarAsync(
            ListarFuncionariosPaginadoQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            ParametrosPaginacao.Validar(query.Page, query.PageSize);

            if (!Enum.IsDefined(query.Status) ||
                !Enum.IsDefined(query.OrdenarPor) ||
                !Enum.IsDefined(query.Direcao))
            {
                throw new ArgumentException("O filtro ou a ordenação informada não é válida.", nameof(query));
            }

            var consultaNormalizada = query with
            {
                Busca = ParametrosPaginacao.NormalizarBusca(query.Busca)
            };

            return _funcionarioConsultaRepository.ListarPaginadoAsync(consultaNormalizada, cancellationToken);
        }
    }
}