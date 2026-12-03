using FornoDigitalApplication.Cupons.Comum;
using FornoDigitalDomain.Enums.Cupons;
using FornoDigitalDomain.Repositories.Cupons;

namespace FornoDigitalApplication.Cupons.EditarCupom
{
    /// <summary>
    /// Novos dados de um cupom. O código não pode ser alterado.
    /// </summary>
    public sealed record EditarCupomCommand(
        Guid Id,
        string Descricao,
        TipoDescontoCupom Tipo,
        decimal Valor,
        decimal? ValorMinimoCompra,
        decimal? DescontoMaximo,
        DateTime InicioUtc,
        DateTime FimUtc,
        int? LimiteUtilizacoes,
        int? LimitePorCliente);

    /// <summary>
    /// Altera um cupom. Depois do primeiro uso, tipo, valor e desconto máximo ficam bloqueados.
    /// </summary>
    public sealed class EditarCupomHandler
    {
        private readonly ICupomRepository _cupomRepository;
        private readonly ICupomConsultaRepository _consultaRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public EditarCupomHandler(
            ICupomRepository cupomRepository,
            ICupomConsultaRepository consultaRepository,
            TimeProvider relogio)
        {
            _cupomRepository = cupomRepository;
            _consultaRepository = consultaRepository;
            _relogio = relogio;
        }

        /// <summary>
        /// Altera o cupom.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Cupom não encontrado.</exception>
        /// <exception cref="ArgumentException">Dados inválidos.</exception>
        /// <exception cref="InvalidOperationException">Alteração bloqueada pelo uso.</exception>
        public async Task<CupomDetalhe> EditarAsync(EditarCupomCommand command, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var cupom = await _cupomRepository.ObterPorIdAsync(command.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Cupom não encontrado.");

            cupom.Editar(
                command.Descricao,
                command.Tipo,
                command.Valor,
                command.ValorMinimoCompra,
                command.DescontoMaximo,
                command.InicioUtc,
                command.FimUtc,
                command.LimiteUtilizacoes,
                command.LimitePorCliente);

            await _cupomRepository.AtualizarAsync(cupom, cancellationToken);

            return (await _consultaRepository.ObterPorIdAsync(cupom.Id, _relogio.GetUtcNow().UtcDateTime, cancellationToken))!;
        }
    }
}
