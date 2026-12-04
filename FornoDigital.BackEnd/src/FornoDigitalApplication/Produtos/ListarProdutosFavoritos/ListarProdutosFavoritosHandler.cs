using FornoDigitalApplication.Produtos.ListarProdutosPaginado;

namespace FornoDigitalApplication.Produtos.ListarProdutosFavoritos
{
    /// <summary>
    /// Lista os produtos marcados como favoritos, exibidos na Visão Geral.
    /// </summary>
    public sealed class ListarProdutosFavoritosHandler
    {
        private readonly IProdutoConsultaRepository _consultaRepository;

        /// <summary>
        /// Inicializa o handler com o repositório de leitura de produtos.
        /// </summary>
        public ListarProdutosFavoritosHandler(IProdutoConsultaRepository consultaRepository)
        {
            _consultaRepository = consultaRepository;
        }

        /// <summary>
        /// Retorna os favoritos ordenados por nome.
        /// </summary>
        public Task<IReadOnlyList<ProdutoListagemItem>> ListarAsync(CancellationToken cancellationToken = default)
        {
            return _consultaRepository.ListarFavoritosAsync(cancellationToken);
        }
    }
}
