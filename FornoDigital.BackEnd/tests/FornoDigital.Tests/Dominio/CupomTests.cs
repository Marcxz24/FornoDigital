using FornoDigitalDomain.Entities.Cupons;
using FornoDigitalDomain.Enums.Cupons;

namespace FornoDigital.Tests.Dominio
{
    public sealed class CupomTests
    {
        private static readonly DateTime Agora = new(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc);

        private static Cupom Criar(
            TipoDescontoCupom tipo = TipoDescontoCupom.Percentual,
            decimal valor = 10m,
            decimal? minimo = null,
            decimal? maximo = null,
            int? limite = null,
            int? limiteCliente = null) =>
            new("natal-10", "Natal", tipo, valor, minimo, maximo, Agora.AddDays(-1), Agora.AddDays(1), limite, limiteCliente);

        [Fact]
        public void Codigo_e_gravado_em_maiusculas()
        {
            Assert.Equal("NATAL-10", Criar().Codigo);
        }

        [Fact]
        public void Codigo_com_caracteres_invalidos_e_recusado()
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new Cupom("natal 10!", "Natal", TipoDescontoCupom.ValorFixo, 5m, null, null, Agora, Agora.AddDays(1), null, null));
        }

        [Fact]
        public void Percentual_arredonda_para_o_centavo_e_respeita_o_maximo()
        {
            Assert.Equal(3.33m, Criar(valor: 10m).CalcularDesconto(33.33m));
            Assert.Equal(5m, Criar(valor: 50m, maximo: 5m).CalcularDesconto(100m));
        }

        [Fact]
        public void Valor_fixo_nunca_passa_do_subtotal()
        {
            Assert.Equal(8m, Criar(TipoDescontoCupom.ValorFixo, 20m).CalcularDesconto(8m));
        }

        [Fact]
        public void Compra_minima_e_validada()
        {
            var cupom = Criar(minimo: 50m);

            Assert.NotNull(cupom.ValidarUso(Agora, 49.99m, clienteIdentificado: false, utilizacoesDoCliente: 0));
            Assert.Null(cupom.ValidarUso(Agora, 50m, clienteIdentificado: false, utilizacoesDoCliente: 0));
        }

        [Fact]
        public void Limite_por_cliente_exige_cliente_identificado()
        {
            var cupom = Criar(limiteCliente: 1);

            Assert.NotNull(cupom.ValidarUso(Agora, 10m, clienteIdentificado: false, utilizacoesDoCliente: 0));
            Assert.Null(cupom.ValidarUso(Agora, 10m, clienteIdentificado: true, utilizacoesDoCliente: 0));
            Assert.NotNull(cupom.ValidarUso(Agora, 10m, clienteIdentificado: true, utilizacoesDoCliente: 1));
        }

        [Fact]
        public void Situacao_considera_validade_e_ativacao()
        {
            var cupom = Criar();

            Assert.Equal(SituacaoCupom.Ativo, cupom.ObterSituacao(Agora));
            Assert.Equal(SituacaoCupom.Agendado, cupom.ObterSituacao(Agora.AddDays(-2)));
            Assert.Equal(SituacaoCupom.Expirado, cupom.ObterSituacao(Agora.AddDays(2)));

            cupom.Desativar();
            Assert.Equal(SituacaoCupom.Inativo, cupom.ObterSituacao(Agora));
        }

        [Fact]
        public void Desconto_maximo_so_vale_para_percentual()
        {
            Assert.ThrowsAny<ArgumentException>(() => Criar(TipoDescontoCupom.ValorFixo, 5m, maximo: 3m));
        }
    }
}
