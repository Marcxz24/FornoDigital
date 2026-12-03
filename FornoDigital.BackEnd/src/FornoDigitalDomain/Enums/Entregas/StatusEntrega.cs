namespace FornoDigitalDomain.Enums.Entregas
{
    /// <summary>
    /// Andamento de uma entrega.
    /// Fluxo permitido: Pendente, depois EmAndamento, depois Concluida. Pendente ou EmAndamento podem ser canceladas.
    /// Concluida e Cancelada são estados finais.
    /// </summary>
    public enum StatusEntrega
    {
        /// <summary>Venda registrada, aguardando a saída do entregador.</summary>
        Pendente = 1,

        /// <summary>O entregador saiu para a entrega.</summary>
        EmAndamento = 2,

        /// <summary>O pedido foi entregue ao cliente.</summary>
        Concluida = 3,

        /// <summary>A entrega foi cancelada.</summary>
        Cancelada = 4
    }
}
