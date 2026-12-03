using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Cupons.Comum;

namespace FornoDigitalApplication.Cupons.ListarUtilizacoesCupom
{
    /// <summary>
    /// Consulta o histórico de utilização de um cupom.
    /// </summary>
    public sealed class ListarUtilizacoesCupomHandler
    {
        private readonly ICupomConsultaRepository _consultaRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public ListarUtilizacoesCupomHandler(ICupomConsultaRepository consultaRepository, TimeProvider relogio)
        {
            _consultaRepository = consultaRepository;
            _relogio = relogio;
        }

        /// <summary>
        /// Retorna uma página das utilizações.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Cupom não encontrado.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Paginação inválida.</exception>
        public async Task<ResultadoPaginado<UtilizacaoCupomItem>> ListarAsync(
            Guid cupomId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            ParametrosPaginacao.Validar(page, pageSize);

            _ = await _consultaRepository.ObterPorIdAsync(cupomId, _relogio.GetUtcNow().UtcDateTime, cancellationToken)
                ?? throw new KeyNotFoundException("Cupom não encontrado.");

            return await _consultaRepository.ListarUtilizacoesAsync(cupomId, page, pageSize, cancellationToken);
        }
    }
}
