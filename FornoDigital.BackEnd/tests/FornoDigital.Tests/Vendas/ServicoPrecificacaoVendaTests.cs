using FornoDigital.Tests.Apoio;
using FornoDigitalApplication.Vendas.Precificacao;
using FornoDigitalDomain.Entities.Clientes;
using FornoDigitalDomain.Entities.Cupons;
using FornoDigitalDomain.Entities.Fidelidade;
using FornoDigitalDomain.Entities.Ofertas;
using FornoDigitalDomain.Entities.Produtos;
using FornoDigitalDomain.Enums.Cupons;
using FornoDigitalDomain.Enums.Produtos;

namespace FornoDigital.Tests.Vendas
{
    public sealed class ServicoPrecificacaoVendaTests
    {
        private static readonly DateTime Agora = new(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc);

        private readonly ClienteRepositoryFake _clientes = new();
        private readonly ProdutoRepositoryFake _produtos = new();
        private readonly OfertaRepositoryFake _ofertas = new();
        private readonly CupomRepositoryFake _cupons = new();
        private readonly ServicoPrecificacaoVenda _servico;

        private readonly Produto _pao;
        private readonly Produto _bolo;

        public ServicoPrecificacaoVendaTests()
        {
            _servico = new ServicoPrecificacaoVenda(
                _clientes, _produtos, _ofertas, _cupons, PoliticaFidelidade.Padrao, new RelogioFixo(Agora));

            _pao = new Produto("Pão francês", null, 0.80m, true, UnidadeMedidaProduto.Unidade, false, null);
            _bolo = new Produto("Bolo de cenoura", null, 40m, true, UnidadeMedidaProduto.Unidade, true, 2m);
            _produtos.Produtos.AddRange([_pao, _bolo]);
        }

        private Cliente CriarCliente(int saldo)
        {
            var cliente = Definir.Propriedade(new Cliente("Maria", "11999990000"), nameof(Cliente.SaldoPontos), saldo);
            _clientes.Clientes.Add(cliente);
            return cliente;
        }

        private Task<PrecificacaoVenda> Calcular(
            IReadOnlyCollection<ItemPedidoVenda> itens,
            Guid? clienteId = null,
            string? cupom = null,
            decimal manual = 0m,
            int pontos = 0,
            bool exigirValidos = false) =>
            _servico.CalcularAsync(new EntradaPrecificacaoVenda(clienteId, itens, cupom, manual, pontos), exigirValidos);

        [Fact]
        public async Task Preco_vem_do_cadastro()
        {
            var resultado = await Calcular([new(_bolo.Id, 1m)]);

            Assert.Equal(40m, resultado.Subtotal);
            Assert.Equal(40m, resultado.Total);
        }

        [Fact]
        public async Task Oferta_e_aplicada_e_o_excedente_sai_pelo_preco_normal()
        {
            _ofertas.Ofertas.Add(new Oferta("Pão em dobro", null, _pao.Id, 0.50m, 0.80m, Agora.AddHours(-1), Agora.AddHours(1), 10m, null));

            var resultado = await Calcular([new(_pao.Id, 15m)]);

            Assert.Equal(2, resultado.Itens.Count);
            Assert.Equal(10m, resultado.Itens.Single(i => i.OfertaId is not null).Quantidade);
            Assert.Equal(5m + 4m, resultado.Subtotal);
            Assert.Equal(3m, resultado.DescontoOfertas);
        }

        [Fact]
        public async Task Linhas_repetidas_do_mesmo_produto_sao_somadas()
        {
            var resultado = await Calcular([new(_pao.Id, 2m), new(_pao.Id, 3m)]);

            Assert.Single(resultado.Itens);
            Assert.Equal(5m, resultado.Itens[0].Quantidade);
        }

        [Fact]
        public async Task Cupom_percentual_sobre_o_subtotal()
        {
            _cupons.Cupons.Add(new Cupom("DEZ", "10%", TipoDescontoCupom.Percentual, 10m, null, null, Agora.AddDays(-1), Agora.AddDays(1), null, null));

            var resultado = await Calcular([new(_bolo.Id, 1m)], cupom: " dez ");

            Assert.Equal(4m, resultado.DescontoCupom);
            Assert.Equal("DEZ", resultado.CodigoCupom);
            Assert.Equal(36m, resultado.Total);
        }

        [Fact]
        public async Task Cupom_invalido_na_previa_volta_com_motivo()
        {
            var resultado = await Calcular([new(_bolo.Id, 1m)], cupom: "NAOEXISTE");

            Assert.Equal(0m, resultado.DescontoCupom);
            Assert.Equal("Cupom não encontrado.", resultado.MensagemCupom);
        }

        [Fact]
        public async Task Cupom_invalido_no_registro_interrompe()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                Calcular([new(_bolo.Id, 1m)], cupom: "NAOEXISTE", exigirValidos: true));
        }

        [Fact]
        public async Task Pontos_sao_resgatados_e_ganhos_sobre_o_total_pago()
        {
            var cliente = CriarCliente(saldo: 300);

            var resultado = await Calcular([new(_bolo.Id, 1m)], clienteId: cliente.Id, pontos: 200);

            Assert.Equal(10m, resultado.DescontoPontos);
            Assert.Equal(30m, resultado.Total);
            Assert.Equal(30, resultado.PontosGanhos);
            Assert.Equal(300, resultado.SaldoPontosCliente);
        }

        [Fact]
        public async Task Resgate_acima_do_permitido_no_registro_interrompe()
        {
            var cliente = CriarCliente(saldo: 1000);

            // Compra de R$ 40,00: no máximo R$ 20,00 (400 pontos).
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                Calcular([new(_bolo.Id, 1m)], clienteId: cliente.Id, pontos: 500, exigirValidos: true));
        }

        [Fact]
        public async Task Sem_cliente_nao_ha_pontos()
        {
            var resultado = await Calcular([new(_bolo.Id, 1m)], pontos: 100);

            Assert.Equal(0, resultado.PontosResgatados);
            Assert.NotNull(resultado.MensagemPontos);
            Assert.Equal(0, resultado.PontosGanhos);
        }

        [Fact]
        public async Task Desconto_manual_nao_pode_passar_do_valor_apos_cupom()
        {
            await Assert.ThrowsAnyAsync<ArgumentException>(() => Calcular([new(_bolo.Id, 1m)], manual: 40.01m));
        }

        [Fact]
        public async Task Estoque_insuficiente_e_aviso_na_previa_e_erro_no_registro()
        {
            var previa = await Calcular([new(_bolo.Id, 3m)]);
            Assert.NotEmpty(previa.Avisos);

            await Assert.ThrowsAsync<InvalidOperationException>(() => Calcular([new(_bolo.Id, 3m)], exigirValidos: true));
        }

        [Fact]
        public async Task Produto_indisponivel_e_recusado()
        {
            _pao.AlterarDisponibilidade(false);

            await Assert.ThrowsAsync<InvalidOperationException>(() => Calcular([new(_pao.Id, 1m)]));
        }
    }
}
