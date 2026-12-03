using FornoDigitalDomain.Enums.Vendas;
using FornoDigitalDomain.Common;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace FornoDigitalDomain.Entities.Vendas
{
    /// <summary>
    /// Representa a entidade de domínio <see cref="Venda"/> no sistema, responsável por gerenciar 
    /// as informações financeiras (subtotal, descontos e total final), o cliente associado 
    /// e a coleção encapsulada de itens que compõem a transação comercial.
    /// </summary>
    public class Venda : EntityBase
    {
        /// <summary>
        /// Obtém o identificador único universal (UUID) opcional do cliente vinculado a esta venda.
        /// </summary>
        public Guid? ClienteId { get; private set; }

        /// <summary>
        /// Obtém a forma de pagamento utilizada na venda.
        /// </summary>
        public FormaPagamento FormaPagamento { get; private set; }

        /// <summary>
        /// Obtém uma visualização somente leitura (<see cref="IReadOnlyCollection{T}"/>) 
        /// dos itens que compõem esta venda, garantindo a proteção e integridade do encapsulamento interno.
        /// </summary>
        public IReadOnlyCollection<ItemVenda> Itens => _itens.AsReadOnly();

        /// <summary>
        /// Coleção interna mutável de itens (<see cref="ItemVenda"/>) associados à venda.
        /// </summary>
        private readonly List<ItemVenda> _itens = new();

        /// <summary>
        /// Obtém o valor subtotal acumulado.
        /// </summary>
        public decimal Subtotal { get; private set; }

        /// <summary>
        /// Obtém o valor monetário total concedido como desconto sobre o subtotal da venda.
        /// É a soma do desconto do cupom, do resgate de pontos e do desconto manual.
        /// Os preços de oferta não entram aqui: eles já reduzem o preço de cada item.
        /// </summary>
        public decimal Desconto { get; private set; }

        /// <summary>
        /// Parte do desconto concedida pelo cupom.
        /// </summary>
        public decimal DescontoCupom { get; private set; }

        /// <summary>
        /// Parte do desconto paga com pontos de fidelidade.
        /// </summary>
        public decimal DescontoPontos { get; private set; }

        /// <summary>
        /// Parte do desconto informada manualmente no caixa.
        /// Calculada a partir das demais para manter compatibilidade com as vendas antigas.
        /// </summary>
        public decimal DescontoManual => Desconto - DescontoCupom - DescontoPontos;

        /// <summary>
        /// Economia obtida com as ofertas do dia (diferença entre o preço original e o praticado nos itens).
        /// </summary>
        public decimal DescontoOfertas => _itens.Sum(item => item.DescontoOferta);

        /// <summary>
        /// Código do cupom usado na venda, preservado para o histórico.
        /// </summary>
        public string? CodigoCupom { get; private set; }

        /// <summary>
        /// Pontos de fidelidade resgatados na venda.
        /// </summary>
        public int PontosResgatados { get; private set; }

        /// <summary>
        /// Pontos de fidelidade ganhos na venda.
        /// </summary>
        public int PontosGanhos { get; private set; }

        /// <summary>
        /// Chave enviada pelo frontend para evitar que a mesma venda seja registrada duas vezes
        /// quando a requisição é repetida por falha de comunicação.
        /// </summary>
        public Guid? ChaveIdempotencia { get; private set; }

        /// <summary>
        /// Valor final da venda, armazenado e recalculado ao adicionar itens
        /// ou aplicar desconto.
        /// </summary>
        public decimal Total { get; private set; }

        // Construtor usado pelo Entity Framework Core.
        private Venda()
        {
        }

        /// <summary>
        /// Inicia uma venda com a forma de pagamento informada,
        /// opcionalmente associada a um cliente.
        /// </summary>
        public Venda(FormaPagamento formaPagamento, Guid? clienteId = null)
        {
            if (!Enum.IsDefined(formaPagamento))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(formaPagamento),
                    "A forma de pagamento informada não é válida.");
            }

            if (clienteId == Guid.Empty)
            {
                throw new ArgumentException(
                    "O identificador do cliente não pode ser vazio.",
                    nameof(clienteId));
            }

            FormaPagamento = formaPagamento;
            ClienteId = clienteId;
        }

        /// <summary>
        /// Adiciona um item à venda.
        /// </summary>
        public void AdicionarItem(ItemVenda item)
        {
            ArgumentNullException.ThrowIfNull(item);

            item.AssociarAVenda(Id);
            _itens.Add(item);

            RecalcularValores();
        }

        /// <summary>
        /// Define a chave de idempotência da venda.
        /// </summary>
        public void DefinirChaveIdempotencia(Guid chave)
        {
            if (chave == Guid.Empty)
            {
                throw new ArgumentException("A chave de idempotência não pode ser vazia.", nameof(chave));
            }

            ChaveIdempotencia = chave;
        }

        /// <summary>
        /// Aplica os descontos da venda identificando a origem de cada um.
        /// Deve ser chamado depois de adicionar todos os itens.
        /// </summary>
        /// <param name="descontoCupom">Desconto do cupom.</param>
        /// <param name="codigoCupom">Código do cupom, quando houver.</param>
        /// <param name="descontoManual">Desconto manual informado no caixa.</param>
        /// <param name="descontoPontos">Desconto pago com pontos.</param>
        /// <param name="pontosResgatados">Pontos usados no resgate.</param>
        /// <exception cref="ArgumentOutOfRangeException">Valores negativos, com mais de duas casas ou acima do subtotal.</exception>
        public void AplicarDescontos(
            decimal descontoCupom,
            string? codigoCupom,
            decimal descontoManual,
            decimal descontoPontos,
            int pontosResgatados)
        {
            ValidarParteDesconto(descontoCupom, nameof(descontoCupom));
            ValidarParteDesconto(descontoManual, nameof(descontoManual));
            ValidarParteDesconto(descontoPontos, nameof(descontoPontos));

            if (pontosResgatados < 0 || (pontosResgatados == 0) != (descontoPontos == 0))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pontosResgatados),
                    "Os pontos resgatados não correspondem ao desconto em pontos.");
            }

            if ((descontoCupom > 0) != !string.IsNullOrWhiteSpace(codigoCupom))
            {
                throw new ArgumentException(
                    "O código do cupom deve ser informado junto com o desconto do cupom.",
                    nameof(codigoCupom));
            }

            AplicarDesconto(descontoCupom + descontoManual + descontoPontos);

            DescontoCupom = descontoCupom;
            DescontoPontos = descontoPontos;
            CodigoCupom = descontoCupom > 0 ? codigoCupom : null;
            PontosResgatados = pontosResgatados;
        }

        /// <summary>
        /// Registra os pontos de fidelidade ganhos na venda.
        /// </summary>
        public void RegistrarPontosGanhos(int pontos)
        {
            if (pontos < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pontos), "Os pontos ganhos não podem ser negativos.");
            }

            if (pontos > 0 && ClienteId is null)
            {
                throw new InvalidOperationException("Vendas sem cliente identificado não acumulam pontos.");
            }

            PontosGanhos = pontos;
        }

        private static void ValidarParteDesconto(decimal valor, string parametro)
        {
            if (valor < 0)
            {
                throw new ArgumentOutOfRangeException(parametro, "O desconto não pode ser negativo.");
            }

            if (valor != decimal.Round(valor, 2))
            {
                throw new ArgumentOutOfRangeException(parametro, "O desconto deve ter no máximo duas casas decimais.");
            }
        }

        /// <summary>
        /// Define o desconto total da venda.
        /// Mantido para compatibilidade: o valor é tratado como desconto manual.
        /// </summary>
        public void AplicarDesconto(decimal desconto)
        {
            if (desconto < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(desconto),
                    "O desconto não pode ser negativo.");
            }

            if (desconto > Subtotal)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(desconto),
                    "O desconto não pode ser maior que o subtotal da venda.");
            }

            if (desconto != decimal.Round(desconto, 2))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(desconto),
                    "O desconto deve ter no máximo duas casas decimais.");
            }

            Desconto = desconto;

            RecalcularValores();
        }

        /// <summary>
        /// Recalcula de forma centralizada os valores financeiros da transação, 
        /// atualizando o <see cref="Subtotal"/> com base na soma dos itens e o <see cref="Total"/> 
        /// deduzindo os descontos aplicados.
        /// </summary>
        private void RecalcularValores()
        {
            Subtotal = _itens.Sum(item => item.Subtotal);
            Total = Subtotal - Desconto;
        }
    }
}
