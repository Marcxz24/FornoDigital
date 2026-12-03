using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Cupons.ListarCuponsPaginado;

namespace FornoDigitalApplication.Cupons.Comum
{
    /// <summary>
    /// Contrato de leitura dos cupons de desconto.
    /// </summary>
    public interface ICupomConsultaRepository
    {
        /// <summary>Retorna uma página de cupons; a situação é avaliada no momento informado.</summary>
        Task<ResultadoPaginado<CupomDetalhe>> ListarPaginadoAsync(
            ListarCuponsPaginadoQuery query,
            DateTime agoraUtc,
            CancellationToken cancellationToken = default);

        /// <summary>Retorna o cupom pelo identificador.</summary>
        Task<CupomDetalhe?> ObterPorIdAsync(Guid id, DateTime agoraUtc, CancellationToken cancellationToken = default);

        /// <summary>Retorna uma página do histórico de utilização do cupom, das mais recentes para as mais antigas.</summary>
        Task<ResultadoPaginado<UtilizacaoCupomItem>> ListarUtilizacoesAsync(
            Guid cupomId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
