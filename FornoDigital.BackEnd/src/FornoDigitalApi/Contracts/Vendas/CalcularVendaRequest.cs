using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Vendas
{
    /// <summary>
    /// Dados para calcular a prévia de uma venda no caixa, sem registrá-la.
    /// </summary>
    public sealed class CalcularVendaRequest
    {
        /// <summary>Cliente identificado (opcional).</summary>
        public Guid? ClienteId { get; init; }

        /// <summary>Produtos e quantidades.</summary>
        [Required(ErrorMessage = "Informe os itens da venda.")]
        [MinLength(1, ErrorMessage = "A venda deve possuir pelo menos um item.")]
        public List<RegistrarVendaItemRequest> Itens { get; init; } = [];

        /// <summary>Código do cupom digitado (opcional).</summary>
        [StringLength(30)]
        public string? CodigoCupom { get; init; }

        /// <summary>Desconto manual.</summary>
        public decimal Desconto { get; init; }

        /// <summary>Pontos que o cliente quer usar.</summary>
        [Range(0, int.MaxValue, ErrorMessage = "Os pontos não podem ser negativos.")]
        public int PontosResgatar { get; init; }
    }
}
