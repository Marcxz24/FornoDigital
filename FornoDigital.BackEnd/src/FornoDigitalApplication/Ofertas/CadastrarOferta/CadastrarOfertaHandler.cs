using FornoDigitalApplication.Ofertas.Comum;
using FornoDigitalDomain.Entities.Ofertas;
using FornoDigitalDomain.Repositories.Ofertas;
using FornoDigitalDomain.Repositories.Produtos;

namespace FornoDigitalApplication.Ofertas.CadastrarOferta
{
    /// <summary>
    /// Dados de uma nova oferta do dia.
    /// </summary>
    public sealed record CadastrarOfertaCommand(
        string Titulo,
        string? Descricao,
        Guid ProdutoId,
        decimal PrecoPromocional,
        DateTime InicioUtc,
        DateTime FimUtc,
        decimal? QuantidadeLimite,
        decimal? LimitePorCliente);

    /// <summary>
    /// Cadastra uma oferta. O preço promocional é comparado com o preço atual do produto,
    /// lido do cadastro, e um produto não pode ter duas ofertas no mesmo período.
    /// </summary>
    public sealed class CadastrarOfertaHandler
    {
        private readonly IOfertaRepository _ofertaRepository;
        private readonly IOfertaConsultaRepository _consultaRepository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public CadastrarOfertaHandler(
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
        /// Cadastra a oferta.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Produto não encontrado.</exception>
        /// <exception cref="ArgumentException">Dados inválidos (preço, período, limites).</exception>
        /// <exception cref="InvalidOperationException">Período encerrado ou conflito com outra oferta do produto.</exception>
        public async Task<OfertaDetalhe> CadastrarAsync(
            CadastrarOfertaCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var produto = await _produtoRepository.ObterPorIdAsync(command.ProdutoId)
                ?? throw new KeyNotFoundException("Produto não encontrado.");

            var agoraUtc = _relogio.GetUtcNow().UtcDateTime;

            var oferta = new Oferta(
                command.Titulo,
                command.Descricao,
                produto.Id,
                command.PrecoPromocional,
                produto.Preco,
                command.InicioUtc,
                command.FimUtc,
                command.QuantidadeLimite,
                command.LimitePorCliente);

            if (oferta.FimUtc <= agoraUtc)
            {
                throw new InvalidOperationException("O encerramento da oferta já passou.");
            }

            if (await _ofertaRepository.ExisteConflitoAsync(produto.Id, oferta.InicioUtc, oferta.FimUtc, null, cancellationToken))
            {
                throw new InvalidOperationException(
                    $"O produto '{produto.Nome}' já possui uma oferta no mesmo período.");
            }

            await _ofertaRepository.AdicionarAsync(oferta, cancellationToken);

            return (await _consultaRepository.ObterPorIdAsync(oferta.Id, agoraUtc, cancellationToken))!;
        }
    }
}
