using FornoDigitalDomain.Enums.Vendas;

namespace FornoDigitalApplication.Vendas.RegistrarVenda
{
    /// <summary>
    /// Dados necessários para registrar uma venda.
    /// Preços, descontos de oferta e de cupom, saldo de pontos e limites são sempre
    /// recalculados no backend; nenhum valor calculado é aceito do frontend.
    /// </summary>
    /// <param name="ClienteId">Identificador opcional do cliente.</param>
    /// <param name="Itens">Produtos e quantidades incluídos na venda.</param>
    /// <param name="FormaPagamento">Forma de pagamento utilizada na venda.</param>
    /// <param name="Desconto">Desconto manual em moeda, com padrão zero.</param>
    /// <param name="CodigoCupom">Código do cupom digitado, quando houver.</param>
    /// <param name="PontosResgatar">Pontos de fidelidade que o cliente quer usar.</param>
    /// <param name="Entrega">Dados da entrega, quando a venda for para entregar.</param>
    /// <param name="ChaveIdempotencia">
    /// Chave gerada pelo frontend para a tentativa de venda; repetir a requisição com a mesma
    /// chave devolve a venda já registrada em vez de criar outra.
    /// </param>
    public sealed record RegistrarVendaCommand(
        Guid? ClienteId,
        IReadOnlyCollection<RegistrarVendaItemCommand> Itens,
        FormaPagamento FormaPagamento,
        decimal Desconto = 0m,
        string? CodigoCupom = null,
        int PontosResgatar = 0,
        DadosEntregaCommand? Entrega = null,
        Guid? ChaveIdempotencia = null);

    /// <summary>
    /// Identifica um produto e a quantidade vendida.
    /// O preço será obtido do cadastro do produto pelo Handler.
    /// </summary>
    public sealed record RegistrarVendaItemCommand(
        Guid ProdutoId,
        decimal Quantidade);

    /// <summary>
    /// Endereço e contato da entrega. É copiado para a entrega e não altera o cadastro do cliente.
    /// </summary>
    public sealed record DadosEntregaCommand(
        string? Cep,
        string Rua,
        string Numero,
        string? Complemento,
        string Bairro,
        string Cidade,
        string? Referencia,
        string TelefoneContato,
        string? Observacoes,
        Guid? EntregadorId);
}
