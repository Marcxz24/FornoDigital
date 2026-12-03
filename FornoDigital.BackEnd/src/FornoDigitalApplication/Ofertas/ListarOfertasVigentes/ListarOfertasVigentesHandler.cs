using FornoDigitalApplication.Ofertas.Comum;

namespace FornoDigitalApplication.Ofertas.ListarOfertasVigentes
{
    /// <summary>
    /// Lista as ofertas ativas agora, usadas para destacar os produtos em promoção no caixa.
    /// </summary>
    public sealed class ListarOfertasVigentesHandler
    {
        private readonly IOfertaConsultaRepository _consultaRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public ListarOfertasVigentesHandler(IOfertaConsultaRepository consultaRepository, TimeProvider relogio)
        {
            _consultaRepository = consultaRepository;
            _relogio = relogio;
        }

        /// <summary>
        /// Retorna as ofertas ativas.
        /// </summary>
        public Task<IReadOnlyList<OfertaDetalhe>> ListarAsync(CancellationToken cancellationToken = default)
        {
            return _consultaRepository.ListarVigentesAsync(_relogio.GetUtcNow().UtcDateTime, cancellationToken);
        }
    }
}
