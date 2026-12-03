namespace FornoDigitalDomain.Enums.Fidelidade
{
    /// <summary>
    /// Origem de uma movimentação de pontos de fidelidade.
    /// </summary>
    public enum TipoMovimentacaoPontos
    {
        /// <summary>Pontos ganhos em uma venda.</summary>
        Acumulo = 1,

        /// <summary>Pontos usados como desconto em uma venda.</summary>
        Resgate = 2,

        /// <summary>Correção feita por um funcionário autorizado, com justificativa.</summary>
        AjusteManual = 3,

        /// <summary>Reservado para o estorno de pontos quando o cancelamento de vendas existir.</summary>
        Estorno = 4,

        /// <summary>Reservado para a expiração de pontos, ainda sem regra definida.</summary>
        Expiracao = 5
    }
}
