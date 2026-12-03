namespace FornoDigitalApplication.Vendas.Precificacao
{
    /// <summary>
    /// Produto e quantidade pedidos. O preço nunca vem de fora: é sempre lido do cadastro.
    /// </summary>
    /// <param name="ProdutoId">Produto pedido.</param>
    /// <param name="Quantidade">Quantidade pedida.</param>
    public sealed record ItemPedidoVenda(Guid ProdutoId, decimal Quantidade);

    /// <summary>
    /// Dados que influenciam o valor de uma venda.
    /// </summary>
    /// <param name="ClienteId">Cliente identificado, quando houver.</param>
    /// <param name="Itens">Produtos e quantidades.</param>
    /// <param name="CodigoCupom">Código do cupom digitado, quando houver.</param>
    /// <param name="DescontoManual">Desconto manual informado no caixa.</param>
    /// <param name="PontosResgatar">Pontos de fidelidade que o cliente quer usar.</param>
    public sealed record EntradaPrecificacaoVenda(
        Guid? ClienteId,
        IReadOnlyCollection<ItemPedidoVenda> Itens,
        string? CodigoCupom,
        decimal DescontoManual,
        int PontosResgatar);
}
