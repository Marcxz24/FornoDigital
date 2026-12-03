using FornoDigitalDomain.Common;
using FornoDigitalDomain.Enums.Fidelidade;

namespace FornoDigitalDomain.Entities.Fidelidade
{
    /// <summary>
    /// Registro imutável de uma entrada ou saída de pontos de fidelidade.
    /// O saldo do cliente é a soma das movimentações; elas nunca são alteradas nem excluídas.
    /// O funcionário responsável é gravado automaticamente pela auditoria (Criado_Por_Funcionario_Id).
    /// </summary>
    public sealed class MovimentacaoPontos : EntityBase
    {
        /// <summary>Tamanho máximo da descrição.</summary>
        public const int TamanhoMaximoDescricao = 200;

        /// <summary>Tamanho máximo da justificativa de ajuste.</summary>
        public const int TamanhoMaximoJustificativa = 300;

        /// <summary>Maior ajuste manual aceito em uma única movimentação.</summary>
        public const int AjusteMaximo = 1_000_000;

        /// <summary>Cliente dono dos pontos.</summary>
        public Guid ClienteId { get; private set; }

        /// <summary>Pontos movimentados: positivo para entradas e negativo para saídas.</summary>
        public int Pontos { get; private set; }

        /// <summary>Origem da movimentação.</summary>
        public TipoMovimentacaoPontos Tipo { get; private set; }

        /// <summary>Descrição exibida no extrato.</summary>
        public string Descricao { get; private set; } = string.Empty;

        /// <summary>Venda relacionada, quando houver.</summary>
        public Guid? VendaId { get; private set; }

        /// <summary>Justificativa obrigatória nos ajustes manuais.</summary>
        public string? Justificativa { get; private set; }

        private MovimentacaoPontos()
        {
        }

        private MovimentacaoPontos(
            Guid clienteId,
            int pontos,
            TipoMovimentacaoPontos tipo,
            string descricao,
            Guid? vendaId,
            string? justificativa)
        {
            if (clienteId == Guid.Empty)
            {
                throw new ArgumentException("O cliente é obrigatório.", nameof(clienteId));
            }

            if (pontos == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pontos), "A movimentação deve ter pontos diferentes de zero.");
            }

            ClienteId = clienteId;
            Pontos = pontos;
            Tipo = tipo;
            Descricao = descricao;
            VendaId = vendaId;
            Justificativa = justificativa;
        }

        /// <summary>
        /// Pontos ganhos em uma venda. Cada venda gera no máximo um acúmulo.
        /// </summary>
        public static MovimentacaoPontos Acumulo(Guid clienteId, Guid vendaId, int pontos)
        {
            ValidarVenda(vendaId);

            if (pontos <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pontos), "O acúmulo deve ter pontos positivos.");
            }

            return new MovimentacaoPontos(
                clienteId,
                pontos,
                TipoMovimentacaoPontos.Acumulo,
                "Pontos ganhos na compra",
                vendaId,
                null);
        }

        /// <summary>
        /// Pontos usados como desconto em uma venda (gravados como valor negativo).
        /// </summary>
        public static MovimentacaoPontos Resgate(Guid clienteId, Guid vendaId, int pontos)
        {
            ValidarVenda(vendaId);

            if (pontos <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pontos), "O resgate deve ter pontos positivos.");
            }

            return new MovimentacaoPontos(
                clienteId,
                -pontos,
                TipoMovimentacaoPontos.Resgate,
                "Pontos usados como desconto na compra",
                vendaId,
                null);
        }

        /// <summary>
        /// Ajuste manual: positivo credita e negativo debita. A justificativa é obrigatória.
        /// </summary>
        public static MovimentacaoPontos AjusteManual(Guid clienteId, int pontos, string justificativa)
        {
            if (pontos == 0 || Math.Abs((long)pontos) > AjusteMaximo)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pontos),
                    $"O ajuste deve ser diferente de zero e de no máximo {AjusteMaximo:N0} pontos.");
            }

            var texto = ValidacaoTexto.Obrigatorio(
                justificativa,
                TamanhoMaximoJustificativa,
                "A justificativa do ajuste",
                nameof(justificativa));

            return new MovimentacaoPontos(
                clienteId,
                pontos,
                TipoMovimentacaoPontos.AjusteManual,
                pontos > 0 ? "Ajuste manual (crédito)" : "Ajuste manual (débito)",
                null,
                texto);
        }

        private static void ValidarVenda(Guid vendaId)
        {
            if (vendaId == Guid.Empty)
            {
                throw new ArgumentException("A venda é obrigatória.", nameof(vendaId));
            }
        }
    }
}
