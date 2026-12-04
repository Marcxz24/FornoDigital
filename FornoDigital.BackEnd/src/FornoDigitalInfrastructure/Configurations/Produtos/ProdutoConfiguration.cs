using FornoDigitalInfrastructure.Configurations.Comum;
using FornoDigitalDomain.Entities.Produtos;
using FornoDigitalInfrastructure.Configurations.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FornoDigitalInfrastructure.Configurations.Produtos
{
    /// <summary>
    /// Configura o mapeamento relacional e as convenções de persistência da entidade <see cref="Produto"/> 
    /// para o banco de dados utilizando o Entity Framework Core.
    /// </summary>
    public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
    {
        /// <summary>
        /// Configura a estrutura da tabela, chaves primárias, restrições, nomes de colunas e tipos de dados para <see cref="Produto"/>.
        /// </summary>
        /// <param name="builder">O construtor de entidades utilizado para configurar o mapeamento (<see cref="EntityTypeBuilder{TEntity}"/>).</param>
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            // Define o nome da tabela no banco de dados SQLite
            builder.ToTable("Produtos");

            // Configura a chave primária da entidade
            builder.HasKey(p => p.Id);

            // Configura a propriedade de identificação única (GUID armazenado como TEXT no SQLite)
            builder.Property(p => p.Id)
                .HasColumnName("Id")
                .HasColumnType("TEXT");

            // Configura o nome do produto (obrigatório, máximo de 150 caracteres)
            builder.Property(p => p.Nome)
                .HasColumnName("Nome")
                .IsRequired()
                .HasMaxLength(150);

            // Configura a descrição detalhada do produto (opcional, máximo de 500 caracteres)
            builder.Property(p => p.Descricao)
                .HasColumnName("Descricao")
                .HasMaxLength(500)
                .IsRequired(false);

            // Configura o preço de venda do produto
            builder.Property(p => p.Preco)
                .HasColumnName("Preco_Venda")
                .HasConversion(new DecimalToCentsConverter())
                .HasColumnType("INTEGER")
                .IsRequired();

            // Configura o status de disponibilidade para comercialização
            builder.Property(p => p.Disponivel)
                .HasColumnName("Disponivel")
                .IsRequired();

            // Configuração da coluna que indica se o produto é favorito (obrigatória, falso por padrão).
            builder.Property(p => p.Favorito)
                .HasColumnName("Favorito")
                .IsRequired();

            // Configura a unidade de medida convertendo o Enum para o seu valor inteiro correspondente
            builder.Property(p => p.UnidadeMedida)
                .HasColumnName("Unidade_Medida")
                .HasConversion<int>()
                .IsRequired();

            // Configura a flag que indica se o produto controla estoque
            builder.Property(p => p.ControlaEstoque)
                .HasColumnName("Controla_Estoque")
                .IsRequired();

            // Configura a quantidade atual disponível em estoque
            builder.Property(p => p.QuantidadeEstoque)
                .HasColumnName("Quantidade_Estoque")
                .IsRequired(false);

            // Configura a propriedade de auditoria que armazena a data e hora exatas da criação do registro do produto.
            builder.Property(p => p.DataCriacao)
                .HasColumnName("Data_Criacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            // Configura a propriedade de auditoria que armazena a data e hora da última alteração nos dados do produto (opcional).
            builder.Property(p => p.DataAtualizacao)
                .HasColumnName("Data_Atualizacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired(false);

            // Ignora a propriedade calculada de domínio para que o EF Core não tente mapeá-la como coluna na tabela
            builder.Ignore(produto => produto.TemEstoque);

            // Índice composto usado pela listagem paginada: atende a ordenação padrão
            // (Nome, com Id como desempate) sem ordenar a tabela inteira em memória.
            builder.HasIndex(produto => new { produto.Nome, produto.Id })
                .HasDatabaseName("IX_Produtos_Nome_Id");

            // Índice usado pela lista de favoritos da Visão Geral, ordenada por nome.
            builder.HasIndex(produto => new { produto.Favorito, produto.Nome })
                .HasDatabaseName("IX_Produtos_Favorito_Nome");

            // Mapeia os códigos de barras em uma tabela própria pertencente ao Produto.
            builder.OwnsMany<CodigoBarrasProduto>(
            produto => produto.CodigosBarras,
            codigo =>
            {
                codigo.ToTable("produtos_codigo_barras");

                codigo.WithOwner()
                    .HasForeignKey("Produto_Id");

                codigo.Property<Guid>("Produto_Id")
                    .HasColumnName("Produto_Id")
                    .HasColumnType("TEXT");

                codigo.Property(item => item.CodigoBarras)
                    .HasColumnName("Codigo_Barras")
                    .HasColumnType("TEXT")
                    .IsRequired();

                codigo.HasKey(
                    "Produto_Id",
                    nameof(CodigoBarrasProduto.CodigoBarras));

                codigo.HasIndex(item => item.CodigoBarras)
                    .IsUnique()
                    .HasDatabaseName("UX_produtos_codigo_barras_Codigo_Barras");
            });

            // Usa a lista privada da entidade para materializar e persistir a coleção.
            builder.Navigation(produto => produto.CodigosBarras)
                .HasField("_codigosBarras")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            // Aplica as configurações padrão de auditoria.
            builder.ConfigurarAutoria();
        }
    }
}