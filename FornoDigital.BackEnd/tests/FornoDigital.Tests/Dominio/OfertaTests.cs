using FornoDigitalDomain.Entities.Ofertas;
using FornoDigitalDomain.Enums.Ofertas;

namespace FornoDigital.Tests.Dominio
{
    public sealed class OfertaTests
    {
        private static readonly DateTime Agora = new(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc);

        private static Oferta Criar(decimal? limite = null, decimal? limiteCliente = null) =>
            new("Pão francês", null, Guid.NewGuid(), 0.50m, 0.80m, Agora.AddHours(-1), Agora.AddHours(5), limite, limiteCliente);

        [Fact]
        public void Preco_promocional_deve_ser_menor_que_o_original()
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new Oferta("Pão", null, Guid.NewGuid(), 0.80m, 0.80m, Agora, Agora.AddHours(1), null, null));
        }

        [Fact]
        public void Fim_deve_ser_posterior_ao_inicio()
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new Oferta("Pão", null, Guid.NewGuid(), 0.50m, 0.80m, Agora, Agora, null, null));
        }

        [Fact]
        public void Situacao_segue_o_periodo_e_o_cancelamento()
        {
            var oferta = Criar();

            Assert.Equal(SituacaoOferta.Ativa, oferta.ObterSituacao(Agora));
            Assert.Equal(SituacaoOferta.Agendada, oferta.ObterSituacao(Agora.AddHours(-2)));
            Assert.Equal(SituacaoOferta.Encerrada, oferta.ObterSituacao(Agora.AddHours(6)));

            oferta.Cancelar(Agora);
            Assert.Equal(SituacaoOferta.Cancelada, oferta.ObterSituacao(Agora));
        }

        [Fact]
        public void Quantidade_promocional_respeita_o_limite_total()
        {
            Assert.Equal(10m, Criar(limite: 10m).CalcularQuantidadePromocional(15m, clienteIdentificado: false, 0m));
        }

        [Fact]
        public void Limite_por_cliente_sem_cliente_nao_aplica_a_oferta()
        {
            var oferta = Criar(limiteCliente: 5m);

            Assert.Equal(0m, oferta.CalcularQuantidadePromocional(3m, clienteIdentificado: false, 0m));
            Assert.Equal(2m, oferta.CalcularQuantidadePromocional(3m, clienteIdentificado: true, 3m));
        }

        [Fact]
        public void Oferta_cancelada_nao_pode_ser_cancelada_de_novo()
        {
            var oferta = Criar();
            oferta.Cancelar(Agora);

            Assert.Throws<InvalidOperationException>(() => oferta.Cancelar(Agora));
        }
    }
}
