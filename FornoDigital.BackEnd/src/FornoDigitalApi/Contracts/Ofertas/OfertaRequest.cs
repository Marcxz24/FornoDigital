using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Ofertas
{
    /// <summary>
    /// Dados de uma oferta do dia. O produto só é usado no cadastro; na edição ele não muda.
    /// </summary>
    public sealed class OfertaRequest
    {
        /// <summary>Título.</summary>
        [Required(ErrorMessage = "Informe o título da oferta.")]
        [StringLength(100)]
        public string Titulo { get; init; } = string.Empty;

        /// <summary>Descrição.</summary>
        [StringLength(300)]
        public string? Descricao { get; init; }

        /// <summary>Produto em promoção (somente no cadastro).</summary>
        public Guid? ProdutoId { get; init; }

        /// <summary>Preço promocional; deve ser menor que o preço atual do produto.</summary>
        public decimal PrecoPromocional { get; init; }

        /// <summary>Início (ISO 8601; convertido para UTC).</summary>
        public DateTime Inicio { get; init; }

        /// <summary>Encerramento (ISO 8601; convertido para UTC).</summary>
        public DateTime Fim { get; init; }

        /// <summary>Quantidade total com preço promocional (opcional).</summary>
        public decimal? QuantidadeLimite { get; init; }

        /// <summary>Quantidade máxima por cliente (opcional; exige cliente identificado na venda).</summary>
        public decimal? LimitePorCliente { get; init; }
    }
}
