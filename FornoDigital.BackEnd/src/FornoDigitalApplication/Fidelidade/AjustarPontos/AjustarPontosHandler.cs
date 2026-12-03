using FornoDigitalApplication.Common.Transacoes;
using FornoDigitalDomain.Entities.Fidelidade;
using FornoDigitalDomain.Repositories.Clientes;
using FornoDigitalDomain.Repositories.Fidelidade;

namespace FornoDigitalApplication.Fidelidade.AjustarPontos
{
    /// <summary>
    /// Ajuste manual de pontos.
    /// </summary>
    /// <param name="ClienteId">Cliente.</param>
    /// <param name="Pontos">Positivo credita, negativo debita.</param>
    /// <param name="Justificativa">Motivo do ajuste (obrigatório).</param>
    public sealed record AjustarPontosCommand(Guid ClienteId, int Pontos, string Justificativa);

    /// <summary>
    /// Registra um ajuste manual de pontos com justificativa. O saldo nunca fica negativo,
    /// e o funcionário responsável é gravado pela auditoria.
    /// </summary>
    public sealed class AjustarPontosHandler
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IMovimentacaoPontosRepository _movimentacaoPontosRepository;
        private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public AjustarPontosHandler(
            IClienteRepository clienteRepository,
            IMovimentacaoPontosRepository movimentacaoPontosRepository,
            IUnidadeDeTrabalho unidadeDeTrabalho)
        {
            _clienteRepository = clienteRepository;
            _movimentacaoPontosRepository = movimentacaoPontosRepository;
            _unidadeDeTrabalho = unidadeDeTrabalho;
        }

        /// <summary>
        /// Registra o ajuste.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Cliente não encontrado.</exception>
        /// <exception cref="ArgumentException">Pontos ou justificativa inválidos.</exception>
        /// <exception cref="InvalidOperationException">O débito deixaria o saldo negativo.</exception>
        public Task AjustarAsync(AjustarPontosCommand command, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var movimentacao = MovimentacaoPontos.AjusteManual(command.ClienteId, command.Pontos, command.Justificativa);

            return _unidadeDeTrabalho.ExecutarEmTransacaoAsync(async () =>
            {
                _ = await _clienteRepository.ObterPorIdAsync(command.ClienteId)
                    ?? throw new KeyNotFoundException("Cliente não encontrado.");

                if (!await _movimentacaoPontosRepository.RegistrarAsync(movimentacao, cancellationToken))
                {
                    throw new InvalidOperationException("O débito deixaria o saldo de pontos do cliente negativo.");
                }
            }, cancellationToken);
        }
    }
}
