using FornoDigitalDomain.Entities.Entregas;

namespace FornoDigitalDomain.Repositories.Entregas
{
    /// <summary>
    /// Contrato de gravação e consulta simples dos entregadores.
    /// </summary>
    public interface IEntregadorRepository
    {
        /// <summary>Busca um entregador, com rastreamento.</summary>
        Task<Entregador?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>Lista todos os entregadores, ordenados pelo nome.</summary>
        Task<IReadOnlyList<Entregador>> ListarAsync(bool somenteAtivos, CancellationToken cancellationToken = default);

        /// <summary>Indica se já existe outro entregador com o mesmo nome (sem diferenciar maiúsculas).</summary>
        Task<bool> ExisteNomeAsync(string nome, Guid? ignorarId = null, CancellationToken cancellationToken = default);

        /// <summary>Adiciona e salva um entregador.</summary>
        Task AdicionarAsync(Entregador entregador, CancellationToken cancellationToken = default);

        /// <summary>Salva as alterações de um entregador.</summary>
        Task AtualizarAsync(Entregador entregador, CancellationToken cancellationToken = default);
    }
}
