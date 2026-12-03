namespace FornoDigitalDomain.Enums.Cupons
{
    /// <summary>
    /// Forma de cálculo do desconto de um cupom.
    /// </summary>
    public enum TipoDescontoCupom
    {
        /// <summary>Valor em reais descontado do subtotal.</summary>
        ValorFixo = 1,

        /// <summary>Percentual aplicado sobre o subtotal, com teto opcional.</summary>
        Percentual = 2
    }
}
