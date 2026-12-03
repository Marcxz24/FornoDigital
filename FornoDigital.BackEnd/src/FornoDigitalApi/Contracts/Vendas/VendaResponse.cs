using FornoDigitalDomain.Entities.Vendas;
using FornoDigitalDomain.Enums.Vendas;

namespace FornoDigitalApi.Contracts.Vendas
{
    /// <summary>
    /// Venda devolvida pela API, com a origem de cada desconto.
    /// </summary>
    /// <param name="Id">Identificador da venda.</param>
    /// <param name="ClienteId">Cliente, quando identificado.</param>
    /// <param name="Itens">Itens vendidos.</param>
    /// <param name="Subtotal">Soma dos itens pelo preço praticado (já com as ofertas).</param>
    /// <param name="Desconto">Desconto total (cupom + manual + pontos).</param>
    /// <param name="Total">Valor pago.</param>
    /// <param name="FormaPagamento">Forma de pagamento.</param>
    /// <param name="DataCriacao">Data da venda (UTC).</param>
    /// <param name="DescontoOfertas">Economia com as ofertas do dia (já refletida no subtotal).</param>
    /// <param name="DescontoCupom">Desconto do cupom.</param>
    /// <param name="CodigoCupom">Código do cupom usado.</param>
    /// <param name="DescontoManual">Desconto manual.</param>
    /// <param name="DescontoPontos">Desconto pago com pontos.</param>
    /// <param name="PontosResgatados">Pontos usados.</param>
    /// <param name="PontosGanhos">Pontos ganhos.</param>
    public sealed record VendaResponse(
        Guid Id,
        Guid? ClienteId,
        IReadOnlyList<ItemVendaResponse> Itens,
        decimal Subtotal,
        decimal Desconto,
        decimal Total,
        FormaPagamento FormaPagamento,
        DateTime DataCriacao,
        decimal DescontoOfertas,
        decimal DescontoCupom,
        string? CodigoCupom,
        decimal DescontoManual,
        decimal DescontoPontos,
        int PontosResgatados,
        int PontosGanhos)
    {
        /// <summary>
        /// Converte a venda para o contrato da API.
        /// </summary>
        public static VendaResponse DeVenda(Venda venda) =>
            new(
                Id: venda.Id,
                ClienteId: venda.ClienteId,
                Itens: venda.Itens.Select(ItemVendaResponse.DeItem).ToList(),
                Subtotal: venda.Subtotal,
                Desconto: venda.Desconto,
                Total: venda.Total,
                FormaPagamento: venda.FormaPagamento,
                DataCriacao: venda.DataCriacao,
                DescontoOfertas: venda.DescontoOfertas,
                DescontoCupom: venda.DescontoCupom,
                CodigoCupom: venda.CodigoCupom,
                DescontoManual: venda.DescontoManual,
                DescontoPontos: venda.DescontoPontos,
                PontosResgatados: venda.PontosResgatados,
                PontosGanhos: venda.PontosGanhos);
    }
}
