using FornoDigitalDomain.Entities.Cupons;

namespace FornoDigitalDomain.Repositories.Cupons
{
    /// <summary>
    /// Contrato de gravação dos cupons e de suas utilizações.
    /// </summary>
    public interface ICupomRepository
    {
        /// <summary>Busca um cupom, com rastreamento.</summary>
        Task<Cupom?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>Busca um cupom pelo código já normalizado.</summary>
        Task<Cupom?> ObterPorCodigoAsync(string codigoNormalizado, CancellationToken cancellationToken = default);

        /// <summary>Indica se o código normalizado já está em uso.</summary>
        Task<bool> ExisteCodigoAsync(string codigoNormalizado, CancellationToken cancellationToken = default);

        /// <summary>Adiciona e salva um cupom.</summary>
        Task AdicionarAsync(Cupom cupom, CancellationToken cancellationToken = default);

        /// <summary>Salva as alterações de um cupom.</summary>
        Task AtualizarAsync(Cupom cupom, CancellationToken cancellationToken = default);

        /// <summary>Quantas vendas do cliente já usaram o cupom.</summary>
        Task<int> ContarUtilizacoesDoClienteAsync(Guid cupomId, Guid clienteId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Incrementa as utilizações do cupom somente se o limite total não for ultrapassado,
        /// em um único comando no banco (seguro contra vendas simultâneas).
        /// Retorna <c>false</c> quando o cupom esgotou.
        /// </summary>
        Task<bool> ReservarUtilizacaoAsync(Guid cupomId, CancellationToken cancellationToken = default);

        /// <summary>Adiciona e salva o registro de utilização.</summary>
        Task AdicionarUtilizacaoAsync(UtilizacaoCupom utilizacao, CancellationToken cancellationToken = default);
    }
}
