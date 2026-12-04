using FornoDigitalDomain.Entities.Produtos;
using FornoDigitalDomain.Enums.Produtos;

namespace FornoDigital.Tests.Dominio
{
    public sealed class ProdutoFavoritoTests
    {
        private static Produto Criar() =>
            new("Pão de queijo", null, 2.50m, true, UnidadeMedidaProduto.Unidade, false, null);

        [Fact]
        public void Produto_novo_nao_e_favorito()
        {
            Assert.False(Criar().Favorito);
        }

        [Fact]
        public void Marcar_e_desmarcar_favorito()
        {
            var produto = Criar();

            produto.AlterarFavorito(true);
            Assert.True(produto.Favorito);
            Assert.NotNull(produto.DataAtualizacao);

            produto.AlterarFavorito(false);
            Assert.False(produto.Favorito);
        }

        [Fact]
        public void Marcar_de_novo_nao_altera_a_data_de_atualizacao()
        {
            var produto = Criar();
            produto.AlterarFavorito(true);
            var dataAtualizacao = produto.DataAtualizacao;

            produto.AlterarFavorito(true);

            Assert.Equal(dataAtualizacao, produto.DataAtualizacao);
        }

        [Fact]
        public void Favorito_nao_depende_da_disponibilidade()
        {
            var produto = Criar();
            produto.AlterarFavorito(true);

            produto.AlterarDisponibilidade(false);

            Assert.True(produto.Favorito);
        }
    }
}
