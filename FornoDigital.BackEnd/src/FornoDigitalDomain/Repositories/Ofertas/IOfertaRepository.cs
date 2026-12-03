using FornoDigitalDomain.Entities.Ofertas;

namespace FornoDigitalDomain.Repositories.Ofertas
{
    /// <summary>
    /// Contrato de gravação e das consultas de ofertas usadas no registro de vendas.
    /// </summary>
    public interface IOfertaRepository
    {
        /// <summary>Busca uma oferta, com rastreamento.</summary>
        Task<Oferta?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>Adiciona e salva uma oferta.</summary>
        Task AdicionarAsync(Oferta oferta, CancellationToken cancellationToken = default);

        /// <summary>Salva as alterações de uma oferta.</summary>
        Task AtualizarAsync(Oferta oferta, CancellationToken cancellationToken = default);

        /// <summary>
        /// Indica se o produto já possui outra oferta não cancelada com período sobreposto.
        /// </summary>
        Task<bool> ExisteConflitoAsync(
            Guid produtoId,
            DateTime inicioUtc,
            DateTime fimUtc,
            Guid? ignorarOfertaId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Ofertas não canceladas cujo período inclui o momento informado, para os produtos da venda.
        /// </summary>
        Task<IReadOnlyList<Oferta>> ObterVigentesAsync(
            IReadOnlyCollection<Guid> produtoIds,
            DateTime agoraUtc,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Quantidade já comprada pelo cliente com o preço desta oferta.
        /// </summary>
        Task<decimal> ObterQuantidadeCompradaPorClienteAsync(
            Guid ofertaId,
            Guid clienteId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Soma a quantidade à quantidade vendida da oferta somente se o limite não for ultrapassado,
        /// em um único comando no banco (seguro contra vendas simultâneas).
        /// Retorna <c>false</c> quando não há quantidade suficiente.
        /// </summary>
        Task<bool> ReservarQuantidadeAsync(
            Guid ofertaId,
            decimal quantidade,
            CancellationToken cancellationToken = default);
    }
}
