using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Enums.Entregas;

namespace FornoDigital.Tests.Dominio
{
    public sealed class EntregaTests
    {
        private static readonly DateTime Agora = new(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc);

        private static Entrega Criar(string bairro = "  Jardim   América ") =>
            new(Guid.NewGuid(), "01310-100", "Rua A", "10", null, bairro, "São Paulo", null, "11999990000", null);

        [Fact]
        public void Bairro_e_normalizado_para_agrupamento()
        {
            Assert.Equal("JARDIM AMERICA", Criar("  jardim   américa ").BairroNormalizado);
            Assert.Equal(Criar("Jardim América").BairroNormalizado, Criar("JARDIM AMERICA").BairroNormalizado);
        }

        [Fact]
        public void Cep_e_gravado_somente_com_digitos()
        {
            Assert.Equal("01310100", Criar().Cep);
        }

        [Fact]
        public void Nova_entrega_fica_pendente()
        {
            Assert.Equal(StatusEntrega.Pendente, Criar().Status);
        }

        [Fact]
        public void Iniciar_exige_entregador()
        {
            Assert.Throws<InvalidOperationException>(() => Criar().Iniciar(Agora));
        }

        [Fact]
        public void Fluxo_completo_ate_concluir()
        {
            var entrega = Criar();
            entrega.AtribuirEntregador(Guid.NewGuid());
            entrega.Iniciar(Agora);
            entrega.Concluir(Agora.AddMinutes(30));

            Assert.Equal(StatusEntrega.Concluida, entrega.Status);
            Assert.Equal(Agora.AddMinutes(30), entrega.DataConclusao);
        }

        [Fact]
        public void Concluir_sem_iniciar_e_recusado()
        {
            var entrega = Criar();
            entrega.AtribuirEntregador(Guid.NewGuid());

            Assert.Throws<InvalidOperationException>(() => entrega.Concluir(Agora));
        }

        [Fact]
        public void Cancelamento_exige_motivo_e_e_final()
        {
            var entrega = Criar();

            Assert.ThrowsAny<ArgumentException>(() => entrega.Cancelar(" ", Agora));

            entrega.Cancelar("Cliente desistiu", Agora);

            Assert.Equal(StatusEntrega.Cancelada, entrega.Status);
            Assert.Throws<InvalidOperationException>(() => entrega.AtribuirEntregador(Guid.NewGuid()));
        }
    }
}
