using FornoDigitalApplication.Ofertas.Comum;
using FornoDigitalDomain.Repositories.Ofertas;
using FornoDigitalDomain.Repositories.Produtos;

namespace FornoDigitalApplication.Ofertas.EditarOferta
{
    /// <summary>
    /// Novos dados de uma oferta. O produto não pode ser trocado.
    /// </summary>
    public sealed record EditarOfertaCommand(
        Guid Id,
        string Titulo,
        string? Descricao,
        decimal PrecoPromocional,
        DateTime InicioUtc,
        DateTime FimUtc,
        decimal? QuantidadeLimite,
        decimal? LimitePorCliente);

    /// <summary>
    /// Altera uma oferta agendada, ativa ou esgotada.
    /// </summary>
    public sealed class EditarOfertaHandler
    {
        private readonly IOfertaRepository _ofertaRepository;
        private readonly IOfertaConsultaRepository _consultaRepository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public EditarOfertaHandler(
            IOfertaRepository ofertaRepository,
            IOfertaConsultaRepository consultaRepository,
            IProdutoRepository produtoRepository,
            TimeProvider relogio)
        {
            _ofertaRepository = ofertaRepository;
            _consultaRepository = consultaRepository;
            _produtoRepository = produtoRepository;
            _relogio = relogio;
        }

        /// <summary>
        /// Altera a oferta.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Oferta ou produto não encontrado.</exception>
        /// <exception cref="ArgumentException">Dados inválidos.</exception>
        /// <exception cref="InvalidOperationException">Oferta finalizada, alteração bloqueada ou conflito de período.</exception>
        public async Task<OfertaDetalhe> EditarAsync(
            EditarOfertaCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var oferta = await _ofertaRepository.ObterPorIdAsync(command.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Oferta não encontrada.");

            var produto = await _produtoRepository.ObterPorIdAsync(oferta.ProdutoId)
                ?? throw new KeyNotFoundException("Produto da oferta não encontrado.");

            var agoraUtc = _relogio.GetUtcNow().UtcDateTime;

            oferta.Editar(
                command.Titulo,
                command.Descricao,
                command.PrecoPromocional,
                produto.Preco,
                command.InicioUtc,
                command.FimUtc,
                command.QuantidadeLimite,
                command.LimitePorCliente,
                agoraUtc);

            if (await _ofertaRepository.ExisteConflitoAsync(oferta.ProdutoId, oferta.InicioUtc, oferta.FimUtc, oferta.Id, cancellationToken))
            {
                throw new InvalidOperationException(
                    $"O produto '{produto.Nome}' já possui outra oferta no mesmo período.");
            }

            await _ofertaRepository.AtualizarAsync(oferta, cancellationToken);

            return (await _consultaRepository.ObterPorIdAsync(oferta.Id, agoraUtc, cancellationToken))!;
        }
    }
}
