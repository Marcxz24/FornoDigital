using FornoDigitalApplication.Entregas.Comum;
using FornoDigitalDomain.Enums.Entregas;
using FornoDigitalDomain.Repositories.Entregas;

namespace FornoDigitalApplication.Entregas.AtualizarStatusEntrega
{
    /// <summary>
    /// Pedido de mudança de status de uma entrega.
    /// </summary>
    /// <param name="EntregaId">Entrega.</param>
    /// <param name="NovoStatus">EmAndamento, Concluida ou Cancelada.</param>
    /// <param name="Motivo">Obrigatório no cancelamento.</param>
    public sealed record AtualizarStatusEntregaCommand(Guid EntregaId, StatusEntrega NovoStatus, string? Motivo);

    /// <summary>
    /// Muda o status de uma entrega seguindo as transições permitidas:
    /// de Pendente para Em andamento, de Em andamento para Concluída, e de Pendente ou Em andamento para Cancelada.
    /// </summary>
    public sealed class AtualizarStatusEntregaHandler
    {
        private readonly IEntregaRepository _entregaRepository;
        private readonly IEntregaConsultaRepository _consultaRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public AtualizarStatusEntregaHandler(
            IEntregaRepository entregaRepository,
            IEntregaConsultaRepository consultaRepository,
            TimeProvider relogio)
        {
            _entregaRepository = entregaRepository;
            _consultaRepository = consultaRepository;
            _relogio = relogio;
        }

        /// <summary>
        /// Aplica a mudança de status.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Entrega não encontrada.</exception>
        /// <exception cref="ArgumentException">Status inválido ou motivo ausente no cancelamento.</exception>
        /// <exception cref="InvalidOperationException">Transição não permitida.</exception>
        public async Task<EntregaDetalhe> AtualizarAsync(
            AtualizarStatusEntregaCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var entrega = await _entregaRepository.ObterPorIdAsync(command.EntregaId, cancellationToken)
                ?? throw new KeyNotFoundException("Entrega não encontrada.");

            var agoraUtc = _relogio.GetUtcNow().UtcDateTime;

            switch (command.NovoStatus)
            {
                case StatusEntrega.EmAndamento:
                    entrega.Iniciar(agoraUtc);
                    break;
                case StatusEntrega.Concluida:
                    entrega.Concluir(agoraUtc);
                    break;
                case StatusEntrega.Cancelada:
                    entrega.Cancelar(command.Motivo ?? string.Empty, agoraUtc);
                    break;
                default:
                    throw new ArgumentException("O status informado não pode ser aplicado manualmente.", nameof(command));
            }

            await _entregaRepository.AtualizarAsync(entrega, cancellationToken);

            return (await _consultaRepository.ObterPorIdAsync(entrega.Id, cancellationToken))!;
        }
    }
}
