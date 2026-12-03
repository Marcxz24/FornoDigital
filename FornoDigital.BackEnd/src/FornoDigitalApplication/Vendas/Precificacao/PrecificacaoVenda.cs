namespace FornoDigitalApplication.Vendas.Precificacao
{
    /// <summary>
    /// Linha calculada da venda. Um mesmo produto pode gerar duas linhas quando só parte
    /// da quantidade cabe na oferta (uma com preço promocional e outra com preço normal).
    /// </summary>
    /// <param name="ProdutoId">Produto.</param>
    /// <param name="NomeProduto">Nome atual do produto.</param>
    /// <param name="Quantidade">Quantidade da linha.</param>
    /// <param name="PrecoUnitario">Preço praticado (promocional, quando houver oferta).</param>
    /// <param name="PrecoOriginal">Preço de tabela, preenchido somente quando há oferta.</param>
    /// <param name="OfertaId">Oferta aplicada.</param>
    /// <param name="TituloOferta">Título da oferta aplicada.</param>
    /// <param name="Subtotal">Quantidade vezes o preço praticado, arredondado ao centavo.</param>
    /// <param name="DescontoOferta">Economia da linha com a oferta.</param>
    public sealed record ItemPrecificado(
        Guid ProdutoId,
        string NomeProduto,
        decimal Quantidade,
        decimal PrecoUnitario,
        decimal? PrecoOriginal,
        Guid? OfertaId,
        string? TituloOferta,
        decimal Subtotal,
        decimal DescontoOferta);

    /// <summary>
    /// Resultado do cálculo de uma venda. É a única fonte dos valores exibidos no caixa
    /// e dos valores gravados no registro da venda.
    /// </summary>
    public sealed record PrecificacaoVenda
    {
        /// <summary>Linhas calculadas.</summary>
        public required IReadOnlyList<ItemPrecificado> Itens { get; init; }

        /// <summary>Soma dos itens pelo preço de tabela.</summary>
        public required decimal SubtotalSemOfertas { get; init; }

        /// <summary>Economia total das ofertas do dia.</summary>
        public required decimal DescontoOfertas { get; init; }

        /// <summary>Soma dos itens pelo preço praticado (base para cupom e demais descontos).</summary>
        public required decimal Subtotal { get; init; }

        /// <summary>Cupom aplicado; <c>null</c> quando não há cupom válido.</summary>
        public Guid? CupomId { get; init; }

        /// <summary>Código do cupom aplicado, normalizado.</summary>
        public string? CodigoCupom { get; init; }

        /// <summary>Desconto do cupom.</summary>
        public required decimal DescontoCupom { get; init; }

        /// <summary>
        /// Motivo pelo qual o cupom digitado não foi aplicado (somente no cálculo de prévia).
        /// </summary>
        public string? MensagemCupom { get; init; }

        /// <summary>Desconto manual.</summary>
        public required decimal DescontoManual { get; init; }

        /// <summary>Pontos resgatados.</summary>
        public required int PontosResgatados { get; init; }

        /// <summary>Desconto pago com pontos.</summary>
        public required decimal DescontoPontos { get; init; }

        /// <summary>
        /// Motivo pelo qual o resgate pedido não foi aplicado (somente no cálculo de prévia).
        /// </summary>
        public string? MensagemPontos { get; init; }

        /// <summary>Valor final a pagar.</summary>
        public required decimal Total { get; init; }

        /// <summary>Pontos que a venda vai gerar para o cliente.</summary>
        public required int PontosGanhos { get; init; }

        /// <summary>Saldo atual de pontos do cliente (zero sem cliente).</summary>
        public required int SaldoPontosCliente { get; init; }

        /// <summary>Maior quantidade de pontos que pode ser usada nesta compra.</summary>
        public required int MaximoPontosResgataveis { get; init; }

        /// <summary>Pontos mínimos para um resgate.</summary>
        public required int PontosMinimosResgate { get; init; }

        /// <summary>Valor de cada ponto no resgate.</summary>
        public required decimal ValorPorPonto { get; init; }

        /// <summary>Avisos que não impedem a prévia (por exemplo, estoque insuficiente).</summary>
        public required IReadOnlyList<string> Avisos { get; init; }
    }
}
