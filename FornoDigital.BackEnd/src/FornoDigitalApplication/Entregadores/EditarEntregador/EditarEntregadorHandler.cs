using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Repositories.Entregas;

namespace FornoDigitalApplication.Entregadores.EditarEntregador
{
    /// <summary>
    /// Novos dados de um entregador.
    /// </summary>
    public sealed record EditarEntregadorCommand(Guid Id, string Nome, string? Telefone);

    /// <summary>
    /// Altera o nome e o telefone de um entregador.
    /// </summary>
    public sealed class EditarEntregadorHandler
    {
        private readonly IEntregadorRepository _entregadorRepository;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public EditarEntregadorHandler(IEntregadorRepository entregadorRepository)
        {
            _entregadorRepository = entregadorRepository;
        }

        /// <summary>
        /// Altera o entregador.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Entregador não encontrado.</exception>
        /// <exception cref="ArgumentException">Nome ou telefone inválidos.</exception>
        /// <exception cref="InvalidOperationException">Já existe outro entregador com o mesmo nome.</exception>
        public async Task<Entregador> EditarAsync(
            EditarEntregadorCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var entregador = await _entregadorRepository.ObterPorIdAsync(command.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Entregador não encontrado.");

            entregador.AtualizarDados(command.Nome, command.Telefone);

            if (await _entregadorRepository.ExisteNomeAsync(entregador.Nome, entregador.Id, cancellationToken))
            {
                throw new InvalidOperationException("Já existe um entregador com este nome.");
            }

            await _entregadorRepository.AtualizarAsync(entregador, cancellationToken);

            return entregador;
        }
    }
}
