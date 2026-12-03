using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Ofertas.Comum;
using FornoDigitalDomain.Enums.Ofertas;

namespace FornoDigitalApplication.Ofertas.ListarOfertasPaginado
{
    /// <summary>
    /// Campos aceitos para ordenar a listagem de ofertas.
    /// </summary>
    public enum OrdenacaoOferta
    {
        /// <summary>Início da oferta.</summary>
        Inicio = 0,

        /// <summary>Título.</summary>
        Titulo = 1,

        /// <summary>Encerramento da oferta.</summary>
        Fim = 2
    }

    /// <summary>
    /// Consulta uma página de ofertas.
    /// </summary>
    /// <param name="Page">Página.</param>
    /// <param name="PageSize">Registros por página.</param>
    /// <param name="Busca">Termo pesquisado no título e no nome do produto.</param>
    /// <param name="Situacao">Filtra pela situação no momento da consulta.</param>
    /// <param name="ProdutoId">Filtra pelo produto.</param>
    /// <param name="OrdenarPor">Campo de ordenação.</param>
    /// <param name="Direcao">Direção.</param>
    public sealed record ListarOfertasPaginadoQuery(
        int Page = ParametrosPaginacao.PaginaPadrao,
        int PageSize = ParametrosPaginacao.TamanhoPaginaPadrao,
        string? Busca = null,
        SituacaoOferta? Situacao = null,
        Guid? ProdutoId = null,
        OrdenacaoOferta OrdenarPor = OrdenacaoOferta.Inicio,
        DirecaoOrdenacao Direcao = DirecaoOrdenacao.Desc);

    /// <summary>
    /// Executa a listagem paginada de ofertas.
    /// </summary>
    public sealed class ListarOfertasPaginadoHandler
    {
        private readonly IOfertaConsultaRepository _consultaRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public ListarOfertasPaginadoHandler(IOfertaConsultaRepository consultaRepository, TimeProvider relogio)
        {
            _consultaRepository = consultaRepository;
            _relogio = relogio;
        }

        /// <summary>
        /// Valida os parâmetros e retorna a página.
        /// </summary>
        /// <exception cref="ArgumentException">Paginação, ordenação ou situação inválidas.</exception>
        public Task<ResultadoPaginado<OfertaDetalhe>> ListarAsync(
            ListarOfertasPaginadoQuery query,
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
