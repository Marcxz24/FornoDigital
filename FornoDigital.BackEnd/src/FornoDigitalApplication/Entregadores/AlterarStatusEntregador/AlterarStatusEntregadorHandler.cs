using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Repositories.Entregas;

namespace FornoDigitalApplication.Entregadores.AlterarStatusEntregador
{
    /// <summary>
    /// Ativa ou desativa um entregador.
    /// </summary>
    public sealed record AlterarStatusEntregadorCommand(Guid Id, bool Ativo);

    /// <summary>
    /// Ativa ou desativa um entregador. Desativar não altera as entregas já atribuídas.
    /// </summary>
    public sealed class AlterarStatusEntregadorHandler
    {
        private readonly IEntregadorRepository _entregadorRepository;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public AlterarStatusEntregadorHandler(IEntregadorRepository entregadorRepository)
        {
            _entregadorRepository = entregadorRepository;
        }

        /// <summary>
        /// Altera a situação do entregador.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Entregador não encontrado.</exception>
        public async Task<Entregador> AlterarAsync(
            AlterarStatusEntregadorCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var entregador = await _entregadorRepository.ObterPorIdAsync(command.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Entregador não encontrado.");

            if (command.Ativo)
            {
                entregador.Ativar();
            }
            else
            {
                entregador.Desativar();
            }

            await _entregadorRepository.AtualizarAsync(entregador, cancellationToken);

            return entregador;
        }
    }
}
