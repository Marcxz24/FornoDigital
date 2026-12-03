using FornoDigitalDomain.Entities.Fidelidade;

namespace FornoDigital.Tests.Dominio
{
    public sealed class PoliticaFidelidadeTests
    {
        private readonly PoliticaFidelidade _politica = PoliticaFidelidade.Padrao;

        [Theory]
        [InlineData("25.99", 25)]
        [InlineData("0.99", 0)]
        [InlineData("100", 100)]
        [InlineData("0", 0)]
        public void Pontos_ganhos_sao_arredondados_para_baixo(string valorPago, int esperado)
        {
            var valor = decimal.Parse(valorPago, System.Globalization.CultureInfo.InvariantCulture);

            Assert.Equal(esperado, _politica.CalcularPontosGanhos(valor));
        }

        [Fact]
        public void Cem_pontos_valem_cinco_reais()
        {
            Assert.Equal(5.00m, _politica.CalcularDescontoResgate(100));
        }

        [Fact]
        public void Resgate_limitado_a_metade_do_valor_da_compra()
        {
            // R$ 20,00 de compra: no máximo R$ 10,00 em pontos = 200 pontos.
            Assert.Equal(200, _politica.CalcularMaximoResgatavel(saldo: 1000, valorBase: 20m));
        }

        [Fact]
        public void Sem_alcancar_o_minimo_nao_ha_resgate()
        {
            Assert.Equal(0, _politica.CalcularMaximoResgatavel(saldo: 99, valorBase: 100m));
        }

        [Fact]
        public void Resgate_acima_do_saldo_e_recusado()
        {
            var erro = Assert.Throws<InvalidOperationException>(() => _politica.ValidarResgate(300, saldo: 200, valorBase: 100m));
            Assert.Contains("200", erro.Message);
        }

        [Fact]
        public void Resgate_abaixo_do_minimo_e_recusado()
        {
            Assert.Throws<InvalidOperationException>(() => _politica.ValidarResgate(50, saldo: 500, valorBase: 100m));
        }
    }
}
