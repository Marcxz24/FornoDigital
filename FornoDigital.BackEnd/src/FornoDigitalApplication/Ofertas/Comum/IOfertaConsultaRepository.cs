using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Ofertas.ListarOfertasPaginado;

namespace FornoDigitalApplication.Ofertas.Comum
{
    /// <summary>
    /// Contrato de leitura das ofertas do dia.
    /// </summary>
    public interface IOfertaConsultaRepository
    {
        /// <summary>Retorna uma página de ofertas; a situação é avaliada no momento informado.</summary>
        Task<ResultadoPaginado<OfertaDetalhe>> ListarPaginadoAsync(
            ListarOfertasPaginadoQuery query,
            DateTime agoraUtc,
            CancellationToken cancellationToken = default);

        /// <summary>Retorna a oferta pelo identificador.</summary>
        Task<OfertaDetalhe?> ObterPorIdAsync(Guid id, DateTime agoraUtc, CancellationToken cancellationToken = default);

        /// <summary>Retorna as ofertas ativas no momento, de produtos disponíveis.</summary>
        Task<IReadOnlyList<OfertaDetalhe>> ListarVigentesAsync(DateTime agoraUtc, CancellationToken cancellationToken = default);
    }
}
