using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Entities.Vendas;

namespace FornoDigitalApplication.Vendas.RegistrarVenda
{
    /// <summary>
    /// Resultado do registro de uma venda.
    /// </summary>
    /// <param name="Venda">Venda registrada, com os itens.</param>
    /// <param name="Entrega">Entrega criada junto com a venda, quando houver.</param>
    /// <param name="JaRegistrada">
    /// <c>true</c> quando a requisição foi repetida com a mesma chave de idempotência
    /// e a venda devolvida é a que já existia.
    /// </param>
    public sealed record VendaRegistrada(Venda Venda, Entrega? Entrega, bool JaRegistrada);
}
