using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Cupons.Comum;
using FornoDigitalDomain.Enums.Cupons;

namespace FornoDigitalApplication.Cupons.ListarCuponsPaginado
{
    /// <summary>
    /// Campos aceitos para ordenar a listagem de cupons.
    /// </summary>
    public enum OrdenacaoCupom
    {
        /// <summary>Data de cadastro.</summary>
        DataCadastro = 0,

        /// <summary>Código.</summary>
        Codigo = 1,

        /// <summary>Validade (encerramento).</summary>
        Validade = 2,

        /// <summary>Quantidade de utilizações.</summary>
        Utilizacoes = 3
    }

    /// <summary>
    /// Consulta uma página de cupons.
    /// </summary>
    public sealed record ListarCuponsPaginadoQuery(
        int Page = ParametrosPaginacao.PaginaPadrao,
        int PageSize = ParametrosPaginacao.TamanhoPaginaPadrao,
        string? Busca = null,
        SituacaoCupom? Situacao = null,
        OrdenacaoCupom OrdenarPor = OrdenacaoCupom.DataCadastro,
        DirecaoOrdenacao Direcao = DirecaoOrdenacao.Desc);

    /// <summary>
    /// Executa a listagem paginada de cupons.
    /// </summary>
    public sealed class ListarCuponsPaginadoHandler
    {
        private readonly ICupomConsultaRepository _consultaRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public ListarCuponsPaginadoHandler(ICupomConsultaRepository consultaRepository, TimeProvider relogio)
        {
            _consultaRepository = consultaRepository;
            _relogio = relogio;
        }

        /// <summary>
        /// Valida os parâmetros e retorna a página.
        /// </summary>
        /// <exception cref="ArgumentException">Paginação, ordenação ou situação inválidas.</exception>
        public Task<ResultadoPaginado<CupomDetalhe>> ListarAsync(
            ListarCuponsPaginadoQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            ParametrosPaginacao.Validar(query.Page, query.PageSize);

            if (!Enum.IsDefined(query.OrdenarPor) || !Enum.IsDefined(query.Direcao))
            {
                throw new ArgumentException("A ordenação informada não é válida.", nameof(query));
            }

            if (query.Situacao is { } situacao && !Enum.IsDefined(situacao))
            {
                throw new ArgumentException("A situação informada não é válida.", nameof(query));
            }

            return _consultaRepository.ListarPaginadoAsync(
                query with { Busca = ParametrosPaginacao.NormalizarBusca(query.Busca) },
                _relogio.GetUtcNow().UtcDateTime,
                cancellationToken);
        }
    }
}
