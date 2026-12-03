using FornoDigitalDomain.Entities.Fidelidade;

namespace FornoDigitalDomain.Repositories.Fidelidade
{
    /// <summary>
    /// Contrato de gravação das movimentações de pontos.
    /// </summary>
    public interface IMovimentacaoPontosRepository
    {
        /// <summary>
        /// Grava a movimentação e atualiza o saldo do cliente na mesma operação, de forma atômica.
        /// Retorna <c>false</c>, sem gravar nada, quando a movimentação deixaria o saldo negativo.
        /// Deve ser chamado dentro de uma transação.
        /// </summary>
        Task<bool> RegistrarAsync(MovimentacaoPontos movimentacao, CancellationToken cancellationToken = default);
    }
}
