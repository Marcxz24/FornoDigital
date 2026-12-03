using FornoDigitalApplication.Entregas.Comum;

namespace FornoDigitalApplication.Entregas.ObterEntregaDaVenda
{
    /// <summary>
    /// Consulta a entrega vinculada a uma venda.
    /// </summary>
    public sealed class ObterEntregaDaVendaHandler
    {
        private readonly IEntregaConsultaRepository _consultaRepository;

        /// <summary>
        /// Inicializa o handler com o repositório de leitura de entregas.
        /// </summary>
        public ObterEntregaDaVendaHandler(IEntregaConsultaRepository consultaRepository)
        {
            _consultaRepository = consultaRepository;
        }

        /// <summary>
        /// Retorna a entrega da venda ou <c>null</c> quando a venda não é para entrega.
        /// </summary>
        public Task<EntregaDetalhe?> ObterAsync(Guid vendaId, CancellationToken cancellationToken = default)
        {
            return _consultaRepository.ObterPorVendaAsync(vendaId, cancellationToken);
        }
    }
}
