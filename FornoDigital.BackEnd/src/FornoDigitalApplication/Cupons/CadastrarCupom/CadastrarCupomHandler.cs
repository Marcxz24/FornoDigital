using FornoDigitalApplication.Cupons.Comum;
using FornoDigitalDomain.Entities.Cupons;
using FornoDigitalDomain.Enums.Cupons;
using FornoDigitalDomain.Repositories.Cupons;

namespace FornoDigitalApplication.Cupons.CadastrarCupom
{
    /// <summary>
    /// Dados de um novo cupom.
    /// </summary>
    public sealed record CadastrarCupomCommand(
        string Codigo,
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
    /// Cadastra um cupom ativo. O código é único sem diferenciar maiúsculas e minúsculas.
    /// </summary>
    public sealed class CadastrarCupomHandler
    {
        private readonly ICupomRepository _cupomRepository;
        private readonly ICupomConsultaRepository _consultaRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public CadastrarCupomHandler(
            ICupomRepository cupomRepository,
            ICupomConsultaRepository consultaRepository,
            TimeProvider relogio)
        {
            _cupomRepository = cupomRepository;
            _consultaRepository = consultaRepository;
            _relogio = relogio;
        }

        /// <summary>
        /// Cadastra o cupom.
        /// </summary>
        /// <exception cref="ArgumentException">Dados inválidos.</exception>
        /// <exception cref="InvalidOperationException">Código já cadastrado.</exception>
        public async Task<CupomDetalhe> CadastrarAsync(
            CadastrarCupomCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var cupom = new Cupom(
                command.Codigo,
                command.Descricao,
                command.Tipo,
                command.Valor,
                command.ValorMinimoCompra,
                command.DescontoMaximo,
                command.InicioUtc,
                command.FimUtc,
                command.LimiteUtilizacoes,
                command.LimitePorCliente);

            if (await _cupomRepository.ExisteCodigoAsync(cupom.Codigo, cancellationToken))
            {
                throw new InvalidOperationException($"Já existe um cupom com o código {cupom.Codigo}.");
            }

            await _cupomRepository.AdicionarAsync(cupom, cancellationToken);

            return (await _consultaRepository.ObterPorIdAsync(cupom.Id, _relogio.GetUtcNow().UtcDateTime, cancellationToken))!;
        }
    }
}
