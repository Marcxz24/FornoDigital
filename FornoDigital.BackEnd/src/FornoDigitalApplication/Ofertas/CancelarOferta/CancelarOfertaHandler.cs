using FornoDigitalApplication.Ofertas.Comum;
using FornoDigitalDomain.Repositories.Ofertas;

namespace FornoDigitalApplication.Ofertas.CancelarOferta
{
    /// <summary>
    /// Cancela uma oferta: ela deixa de ser aplicada em novas vendas.
    /// </summary>
    public sealed class CancelarOfertaHandler
    {
        private readonly IOfertaRepository _ofertaRepository;
        private readonly IOfertaConsultaRepository _consultaRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public CancelarOfertaHandler(
            IOfertaRepository ofertaRepository,
            IOfertaConsultaRepository consultaRepository,
            TimeProvider relogio)
        {
            _ofertaRepository = ofertaRepository;
            _consultaRepository = consultaRepository;
            _relogio = relogio;
        }

        /// <summary>
        /// Cancela a oferta.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Oferta não encontrada.</exception>
        /// <exception cref="InvalidOperationException">Oferta já cancelada ou encerrada.</exception>
        public async Task<OfertaDetalhe> CancelarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var oferta = await _ofertaRepository.ObterPorIdAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException("Oferta não encontrada.");

            var agoraUtc = _relogio.GetUtcNow().UtcDateTime;

            oferta.Cancelar(agoraUtc);

            await _ofertaRepository.AtualizarAsync(oferta, cancellationToken);

            return (await _consultaRepository.ObterPorIdAsync(oferta.Id, agoraUtc, cancellationToken))!;
        }
    }
}
