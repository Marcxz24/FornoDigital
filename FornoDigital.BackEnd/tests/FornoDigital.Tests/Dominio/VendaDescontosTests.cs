using FornoDigitalDomain.Entities.Vendas;
using FornoDigitalDomain.Enums.Vendas;

namespace FornoDigital.Tests.Dominio
{
    public sealed class VendaDescontosTests
    {
        private static Venda CriarVenda(Guid? clienteId = null)
        {
            var venda = new Venda(FormaPagamento.Dinheiro, clienteId);
            venda.AdicionarItem(new ItemVenda(Guid.NewGuid(), "Bolo", 1m, 50m));
            venda.AdicionarItem(ItemVenda.ComOferta(Guid.NewGuid(), "Pão", 10m, 0.50m, 0.80m, Guid.NewGuid()));
            return venda;
        }

        [Fact]
        public void Subtotal_usa_o_preco_da_oferta_e_registra_a_economia()
        {
            var venda = CriarVenda();

            Assert.Equal(55m, venda.Subtotal);
            Assert.Equal(3m, venda.DescontoOfertas);
        }

        [Fact]
        public void Descontos_sao_separados_por_origem()
        {
            var venda = CriarVenda(Guid.NewGuid());

            venda.AplicarDescontos(descontoCupom: 5.50m, codigoCupom: "NATAL", descontoManual: 2m, descontoPontos: 5m, pontosResgatados: 100);

            Assert.Equal(12.50m, venda.Desconto);
            Assert.Equal(2m, venda.DescontoManual);
            Assert.Equal(42.50m, venda.Total);
        }

        [Fact]
        public void Desconto_total_nao_pode_passar_do_subtotal()
        {
            var venda = CriarVenda();

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                venda.AplicarDescontos(50m, "NATAL", 10m, 0m, 0));
        }

        [Fact]
        public void Venda_sem_cliente_nao_acumula_pontos()
        {
            Assert.Throws<InvalidOperationException>(() => CriarVenda().RegistrarPontosGanhos(10));
        }

        [Fact]
        public void Oferta_exige_preco_original_maior()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                ItemVenda.ComOferta(Guid.NewGuid(), "Pão", 1m, 0.80m, 0.80m, Guid.NewGuid()));
        }
    }
}
