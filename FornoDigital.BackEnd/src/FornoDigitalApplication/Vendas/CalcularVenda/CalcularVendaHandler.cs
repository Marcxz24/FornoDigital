using FornoDigitalApplication.Vendas.Precificacao;

namespace FornoDigitalApplication.Vendas.CalcularVenda
{
    /// <summary>
    /// Calcula a prévia de uma venda (ofertas, cupom, desconto manual e pontos) sem gravar nada.
    /// O caixa exibe exatamente estes valores; o registro usa o mesmo cálculo.
    /// </summary>
    public sealed class CalcularVendaHandler
    {
        private readonly ServicoPrecificacaoVenda _servicoPrecificacao;

        /// <summary>
        /// Inicializa o handler com o serviço de precificação.
        /// </summary>
        public CalcularVendaHandler(ServicoPrecificacaoVenda servicoPrecificacao)
        {
            _servicoPrecificacao = servicoPrecificacao;
        }

        /// <summary>
        /// Calcula a venda. Cupom ou resgate inválidos não geram erro: voltam com o motivo.
        /// </summary>
        public Task<PrecificacaoVenda> CalcularAsync(
            EntradaPrecificacaoVenda entrada,
            CancellationToken cancellationToken = default)
        {
            return _servicoPrecificacao.CalcularAsync(entrada, exigirValidos: false, cancellationToken);
        }
    }
}
