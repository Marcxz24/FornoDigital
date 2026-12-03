using FornoDigitalDomain.Entities.Entregas;

namespace FornoDigitalDomain.Repositories.Entregas
{
    /// <summary>
    /// Contrato de gravação das entregas.
    /// </summary>
    public interface IEntregaRepository
    {
        /// <summary>Busca uma entrega, com rastreamento, para alteração.</summary>
        Task<Entrega?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>Busca, sem rastreamento, a entrega da venda informada.</summary>
        Task<Entrega?> ObterPorVendaAsync(Guid vendaId, CancellationToken cancellationToken = default);

        /// <summary>Adiciona e salva uma nova entrega.</summary>
        Task AdicionarAsync(Entrega entrega, CancellationToken cancellationToken = default);

        /// <summary>Salva as alterações de uma entrega.</summary>
        Task AtualizarAsync(Entrega entrega, CancellationToken cancellationToken = default);
    }
}
