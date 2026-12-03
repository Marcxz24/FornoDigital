using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Fidelidade
{
    /// <summary>
    /// Ajuste manual de pontos.
    /// </summary>
    public sealed class AjustarPontosRequest
    {
        /// <summary>Pontos: positivo credita, negativo debita.</summary>
        [Range(-1_000_000, 1_000_000, ErrorMessage = "O ajuste deve estar entre -1.000.000 e 1.000.000 pontos.")]
        public int Pontos { get; init; }

        /// <summary>Justificativa do ajuste (obrigatória).</summary>
        [Required(ErrorMessage = "Informe a justificativa do ajuste.")]
        [StringLength(300)]
        public string Justificativa { get; init; } = string.Empty;
    }

    /// <summary>
    /// Regras do programa de fidelidade em vigor, para exibição.
    /// </summary>
    public sealed record RegrasFidelidadeResponse(
        decimal PontosPorReal,
        int PontosMinimosResgate,
        decimal ValorPorPonto,
        decimal PercentualMaximoResgate);
}
