using System.ComponentModel.DataAnnotations;
using FornoDigitalDomain.Enums.Cupons;

namespace FornoDigitalApi.Contracts.Cupons
{
    /// <summary>
    /// Dados de um cupom. O código só é usado no cadastro; na edição ele não muda.
    /// </summary>
    public sealed class CupomRequest
    {
        /// <summary>Código (letras, números, hífen e sublinhado; gravado em maiúsculas).</summary>
        [StringLength(30)]
        public string? Codigo { get; init; }

        /// <summary>Descrição.</summary>
        [Required(ErrorMessage = "Informe a descrição do cupom.")]
        [StringLength(150)]
        public string Descricao { get; init; } = string.Empty;

        /// <summary>Tipo: 1 (valor fixo) ou 2 (percentual).</summary>
        [EnumDataType(typeof(TipoDescontoCupom), ErrorMessage = "Tipo de desconto inválido.")]
        public TipoDescontoCupom Tipo { get; init; }

        /// <summary>Valor em reais (valor fixo) ou percentual (ex.: 10 = 10%).</summary>
        public decimal Valor { get; init; }

        /// <summary>Compra mínima (opcional).</summary>
        public decimal? ValorMinimoCompra { get; init; }

        /// <summary>Desconto máximo, somente para percentual (opcional).</summary>
        public decimal? DescontoMaximo { get; init; }

        /// <summary>Início da validade (ISO 8601; convertido para UTC).</summary>
        public DateTime Inicio { get; init; }

        /// <summary>Fim da validade (ISO 8601; convertido para UTC).</summary>
        public DateTime Fim { get; init; }

        /// <summary>Limite total de utilizações (opcional).</summary>
        [Range(1, int.MaxValue, ErrorMessage = "O limite total deve ser maior que zero.")]
        public int? LimiteUtilizacoes { get; init; }

        /// <summary>Limite de utilizações por cliente (opcional; exige cliente identificado na venda).</summary>
        [Range(1, int.MaxValue, ErrorMessage = "O limite por cliente deve ser maior que zero.")]
        public int? LimitePorCliente { get; init; }
    }

    /// <summary>
    /// Situação do cupom.
    /// </summary>
    public sealed class AlterarStatusCupomRequest
    {
        /// <summary><c>true</c> para ativar, <c>false</c> para desativar.</summary>
        public bool Ativo { get; init; }
    }
}
