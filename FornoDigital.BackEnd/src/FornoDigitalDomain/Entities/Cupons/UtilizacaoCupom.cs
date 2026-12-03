using FornoDigitalDomain.Common;

namespace FornoDigitalDomain.Entities.Cupons
{
    /// <summary>
    /// Registro imutável do uso de um cupom em uma venda.
    /// O funcionário que registrou a venda é gravado pela auditoria (Criado_Por_Funcionario_Id).
    /// </summary>
    public sealed class UtilizacaoCupom : EntityBase
    {
        /// <summary>Cupom utilizado.</summary>
        public Guid CupomId { get; private set; }

        /// <summary>Venda em que o cupom foi usado (única).</summary>
        public Guid VendaId { get; private set; }

        /// <summary>Cliente da venda, quando identificado.</summary>
        public Guid? ClienteId { get; private set; }

        /// <summary>Desconto efetivamente concedido.</summary>
        public decimal ValorDesconto { get; private set; }

        private UtilizacaoCupom()
        {
        }

        /// <summary>
        /// Registra o uso do cupom.
        /// </summary>
        public UtilizacaoCupom(Guid cupomId, Guid vendaId, Guid? clienteId, decimal valorDesconto)
        {
            if (cupomId == Guid.Empty || vendaId == Guid.Empty)
            {
                throw new ArgumentException("O cupom e a venda são obrigatórios.");
            }

            ValidacaoTexto.ValidarValorMonetario(valorDesconto, "O desconto concedido", nameof(valorDesconto));

            CupomId = cupomId;
            VendaId = vendaId;
            ClienteId = clienteId;
            ValorDesconto = valorDesconto;
        }
    }
}
