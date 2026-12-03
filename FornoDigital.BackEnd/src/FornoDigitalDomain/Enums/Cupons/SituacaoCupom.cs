namespace FornoDigitalDomain.Enums.Cupons
{
    /// <summary>
    /// Situação de um cupom, calculada a partir do status, das datas e das utilizações.
    /// </summary>
    public enum SituacaoCupom
    {
        /// <summary>Pode ser usado agora.</summary>
        Ativo = 1,

        /// <summary>O período ainda não começou.</summary>
        Agendado = 2,

        /// <summary>O período terminou.</summary>
        Expirado = 3,

        /// <summary>Atingiu o limite total de utilizações.</summary>
        Esgotado = 4,

        /// <summary>Desativado manualmente.</summary>
        Inativo = 5
    }
}
