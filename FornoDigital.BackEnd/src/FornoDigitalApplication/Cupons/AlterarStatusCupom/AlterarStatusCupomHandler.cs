using FornoDigitalApplication.Cupons.Comum;
using FornoDigitalDomain.Repositories.Cupons;

namespace FornoDigitalApplication.Cupons.AlterarStatusCupom
{
    /// <summary>
    /// Ativa ou desativa um cupom.
    /// </summary>
    public sealed record AlterarStatusCupomCommand(Guid Id, bool Ativo);

    /// <summary>
    /// Ativa ou desativa um cupom. Cupons não são excluídos para preservar o histórico das vendas.
    /// </summary>
    public sealed class AlterarStatusCupomHandler
    {
        private readonly ICupomRepository _cupomRepository;
        private readonly ICupomConsultaRepository _consultaRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public AlterarStatusCupomHandler(
            ICupomRepository cupomRepository,
            ICupomConsultaRepository consultaRepository,
            TimeProvider relogio)
        {
            _cupomRepository = cupomRepository;
            _consultaRepository = consultaRepository;
            _relogio = relogio;
        }

        /// <summary>
        /// Altera a situação do cupom.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Cupom não encontrado.</exception>
        public async Task<CupomDetalhe> AlterarAsync(AlterarStatusCupomCommand command, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var cupom = await _cupomRepository.ObterPorIdAsync(command.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Cupom não encontrado.");

            if (command.Ativo)
            {
                cupom.Ativar();
            }
            else
            {
                cupom.Desativar();
            }

            await _cupomRepository.AtualizarAsync(cupom, cancellationToken);

            return (await _consultaRepository.ObterPorIdAsync(cupom.Id, _relogio.GetUtcNow().UtcDateTime, cancellationToken))!;
        }
    }
}
