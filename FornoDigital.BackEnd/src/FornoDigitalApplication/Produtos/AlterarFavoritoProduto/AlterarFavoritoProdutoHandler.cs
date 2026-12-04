using FornoDigitalDomain.Entities.Produtos;
using FornoDigitalDomain.Repositories.Produtos;

namespace FornoDigitalApplication.Produtos.AlterarFavoritoProduto
{
    /// <summary>Executa o caso de uso de marcar ou desmarcar um produto como favorito.</summary>
    public sealed class AlterarFavoritoProdutoHandler
    {
        private readonly IProdutoRepository _produtoRepository;

        /// <summary>
        /// Inicializa o handler com o repositório de produtos.
        /// </summary>
        public AlterarFavoritoProdutoHandler(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        /// <summary>Altera o favorito e persiste o produto; retorna null se não existir.</summary>
        /// <exception cref="ArgumentException">Identificador vazio.</exception>
        public async Task<Produto?> AlterarAsync(AlterarFavoritoProdutoCommand command)
        {
            ArgumentNullException.ThrowIfNull(command);

            if (command.Id == Guid.Empty)
            {
                throw new ArgumentException(
                    "O identificador do produto não pode ser vazio.",
                    nameof(command));
            }

            var produto = await _produtoRepository.ObterPorIdAsync(command.Id);
            if (produto is null)
            {
                return null;
            }

            produto.AlterarFavorito(command.Favorito);
            await _produtoRepository.AtualizarAsync(produto);
            return produto;
        }
    }
}
