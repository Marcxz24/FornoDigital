namespace FornoDigitalDomain.Enums.Ofertas
{
    /// <summary>
    /// Situação de uma oferta, calculada a partir das datas, da quantidade vendida e do cancelamento.
    /// </summary>
    public enum SituacaoOferta
    {
        /// <summary>Ainda não começou.</summary>
        Agendada = 1,

        /// <summary>Dentro do período e com quantidade disponível.</summary>
        Ativa = 2,

        /// <summary>O período terminou.</summary>
        Encerrada = 3,

        /// <summary>Cancelada manualmente.</summary>
        Cancelada = 4,

        /// <summary>Dentro do período, mas a quantidade promocional acabou.</summary>
        Esgotada = 5
    }
}
