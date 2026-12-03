using FornoDigitalApplication.Entregas.Comum;
using FornoDigitalDomain.Repositories.Entregas;

namespace FornoDigitalApplication.Entregas.AtribuirEntregador
{
    /// <summary>
    /// Pedido de atribuição (ou troca) do entregador de uma entrega.
    /// </summary>
    public sealed record AtribuirEntregadorCommand(Guid EntregaId, Guid EntregadorId);

    /// <summary>
    /// Define o entregador de uma entrega que ainda não terminou. Somente entregadores ativos.
    /// </summary>
    public sealed class AtribuirEntregadorHandler
    {
        private readonly IEntregaRepository _entregaRepository;
        private readonly IEntregadorRepository _entregadorRepository;
        private readonly IEntregaConsultaRepository _consultaRepository;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public AtribuirEntregadorHandler(
            IEntregaRepository entregaRepository,
            IEntregadorRepository entregadorRepository,
            IEntregaConsultaRepository consultaRepository)
        {
            _entregaRepository = entregaRepository;
            _entregadorRepository = entregadorRepository;
            _consultaRepository = consultaRepository;
        }

        /// <summary>
        /// Atribui o entregador.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Entrega ou entregador não encontrado.</exception>
        /// <exception cref="InvalidOperationException">Entregador inativo ou entrega finalizada.</exception>
        public async Task<EntregaDetalhe> AtribuirAsync(
            AtribuirEntregadorCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var entrega = await _entregaRepository.ObterPorIdAsync(command.EntregaId, cancellationToken)
                ?? throw new KeyNotFoundException("Entrega não encontrada.");

            var entregador = await _entregadorRepository.ObterPorIdAsync(command.EntregadorId, cancellationToken)
                ?? throw new KeyNotFoundException("Entregador não encontrado.");

            if (!entregador.Ativo)
            {
                throw new InvalidOperationException($"O entregador '{entregador.Nome}' está inativo.");
            }

            entrega.AtribuirEntregador(entregador.Id);

            await _entregaRepository.AtualizarAsync(entrega, cancellationToken);

            return (await _consultaRepository.ObterPorIdAsync(entrega.Id, cancellationToken))!;
        }
    }
}
