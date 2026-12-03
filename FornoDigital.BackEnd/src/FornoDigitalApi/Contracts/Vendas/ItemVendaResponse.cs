using FornoDigitalDomain.Entities.Vendas;

namespace FornoDigitalApi.Contracts.Vendas
{
    /// <summary>
    /// Item de uma venda devolvido pela API.
    /// </summary>
    /// <param name="Id">Identificador do item.</param>
    /// <param name="ProdutoId">Produto.</param>
    /// <param name="NomeProduto">Nome do produto no momento da venda.</param>
    /// <param name="Quantidade">Quantidade.</param>
    /// <param name="PrecoUnitario">Preço praticado.</param>
    /// <param name="Subtotal">Quantidade vezes o preço praticado.</param>
    /// <param name="OfertaId">Oferta aplicada, quando houver.</param>
    /// <param name="PrecoOriginal">Preço de tabela, preenchido somente quando houve oferta.</param>
    /// <param name="DescontoOferta">Economia do item com a oferta.</param>
    public sealed record ItemVendaResponse(
        Guid Id,
        Guid ProdutoId,
        string NomeProduto,
        decimal Quantidade,
        decimal PrecoUnitario,
        decimal Subtotal,
        Guid? OfertaId,
        decimal? PrecoOriginal,
        decimal DescontoOferta)
    {
        /// <summary>
        /// Converte o item para o contrato da API.
        /// </summary>
        public static ItemVendaResponse DeItem(ItemVenda item) =>
            new(
                Id: item.Id,
                ProdutoId: item.ProdutoId,
                NomeProduto: item.NomeProduto,
                Quantidade: item.Quantidade,
                PrecoUnitario: item.PrecoUnitario,
                Subtotal: item.Subtotal,
                OfertaId: item.OfertaId,
                PrecoOriginal: item.PrecoOriginal,
                DescontoOferta: item.DescontoOferta);
    }
}
