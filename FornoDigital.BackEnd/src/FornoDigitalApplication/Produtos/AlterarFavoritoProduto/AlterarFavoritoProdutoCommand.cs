namespace FornoDigitalApplication.Produtos.AlterarFavoritoProduto
{
    /// <summary>Dados necessários para marcar ou desmarcar um produto como favorito.</summary>
    public sealed record AlterarFavoritoProdutoCommand(Guid Id, bool Favorito);
}
