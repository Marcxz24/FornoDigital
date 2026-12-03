namespace FornoDigitalDomain.Entities.Fidelidade
{
    /// <summary>
    /// Regras do programa de fidelidade, centralizadas em um único lugar.
    /// Para mudar a pontuação ou o resgate, altere apenas os valores de <see cref="Padrao"/>.
    /// </summary>
    /// <param name="PontosPorReal">Pontos ganhos por real efetivamente pago.</param>
    /// <param name="PontosMinimosResgate">Quantidade mínima de pontos em um resgate.</param>
    /// <param name="ValorPorPonto">Valor em reais de cada ponto resgatado.</param>
    /// <param name="PercentualMaximoResgate">
    /// Parte máxima do valor da compra (após cupom e desconto manual) que pode ser paga com pontos (0 a 1).
    /// </param>
    public sealed record PoliticaFidelidade(
        decimal PontosPorReal,
        int PontosMinimosResgate,
        decimal ValorPorPonto,
        decimal PercentualMaximoResgate)
    {
        /// <summary>
        /// Regra em vigor: 1 ponto por R$ 1,00 pago (arredondado para baixo);
        /// resgate a partir de 100 pontos, cada ponto vale R$ 0,05 (100 pontos = R$ 5,00),
        /// limitado a 50% do valor da compra.
        /// </summary>
        public static PoliticaFidelidade Padrao { get; } = new(
            PontosPorReal: 1m,
            PontosMinimosResgate: 100,
            ValorPorPonto: 0.05m,
            PercentualMaximoResgate: 0.5m);

        /// <summary>
        /// Pontos ganhos pelo valor efetivamente pago. Sempre arredonda para baixo:
        /// R$ 25,99 gera 25 pontos. Descontos de qualquer origem não geram pontos,
        /// porque o cálculo usa o total já descontado.
        /// </summary>
        public int CalcularPontosGanhos(decimal valorPago)
        {
            if (valorPago <= 0)
            {
                return 0;
            }

            return (int)decimal.Floor(valorPago * PontosPorReal);
        }

        /// <summary>
        /// Valor em reais do desconto equivalente aos pontos resgatados.
        /// </summary>
        public decimal CalcularDescontoResgate(int pontos)
        {
            if (pontos <= 0)
            {
                return 0m;
            }

            return decimal.Round(pontos * ValorPorPonto, 2, MidpointRounding.ToZero);
        }

        /// <summary>
        /// Maior quantidade de pontos que pode ser resgatada na compra.
        /// Retorna zero quando o cliente não alcança o mínimo de resgate.
        /// </summary>
        /// <param name="saldo">Saldo atual do cliente.</param>
        /// <param name="valorBase">Valor da compra após cupom e desconto manual.</param>
        public int CalcularMaximoResgatavel(int saldo, decimal valorBase)
        {
            if (saldo <= 0 || valorBase <= 0 || ValorPorPonto <= 0)
            {
                return 0;
            }

            var limiteEmReais = decimal.Round(valorBase * PercentualMaximoResgate, 2, MidpointRounding.ToZero);
            var limiteEmPontos = (int)decimal.Floor(limiteEmReais / ValorPorPonto);
            var maximo = Math.Min(saldo, limiteEmPontos);

            return maximo < PontosMinimosResgate ? 0 : maximo;
        }

        /// <summary>
        /// Confere se o resgate é permitido.
        /// </summary>
        /// <exception cref="InvalidOperationException">Resgate abaixo do mínimo, acima do saldo ou do limite da compra.</exception>
        public void ValidarResgate(int pontos, int saldo, decimal valorBase)
        {
            if (pontos <= 0)
            {
                throw new InvalidOperationException("Informe a quantidade de pontos a resgatar.");
            }

            if (pontos < PontosMinimosResgate)
            {
                throw new InvalidOperationException(
                    $"O resgate mínimo é de {PontosMinimosResgate} pontos.");
            }

            if (pontos > saldo)
            {
                throw new InvalidOperationException(
                    $"O cliente possui apenas {saldo} pontos disponíveis.");
            }

            var maximo = CalcularMaximoResgatavel(saldo, valorBase);

            if (pontos > maximo)
            {
                throw new InvalidOperationException(
                    maximo == 0
                        ? "O valor desta compra não permite resgatar pontos."
                        : $"Nesta compra é possível resgatar no máximo {maximo} pontos.");
            }
        }
    }
}
