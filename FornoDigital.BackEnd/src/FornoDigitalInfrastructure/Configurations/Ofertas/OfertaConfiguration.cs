using FornoDigitalDomain.Entities.Ofertas;
using FornoDigitalDomain.Entities.Produtos;
using FornoDigitalInfrastructure.Configurations.Comum;
using FornoDigitalInfrastructure.Configurations.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FornoDigitalInfrastructure.Configurations.Ofertas
{
    /// <summary>
    /// Mapeia <see cref="Oferta"/> para a tabela <c>Ofertas</c>.
    /// Quantidades são gravadas em milésimos (inteiros) para permitir a reserva atômica.
    /// </summary>
    public sealed class OfertaConfiguration : IEntityTypeConfiguration<Oferta>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Oferta> builder)
        {
            builder.ToTable("Ofertas");

            builder.HasKey(oferta => oferta.Id);

            builder.Property(oferta => oferta.Id)
                .HasColumnName("Id")
                .HasColumnType("TEXT");

            builder.Property(oferta => oferta.Titulo)
                .HasColumnName("Titulo")
                .HasMaxLength(Oferta.TamanhoMaximoTitulo)
                .IsRequired();

            builder.Property(oferta => oferta.Descricao)
                .HasColumnName("Descricao")
                .HasMaxLength(Oferta.TamanhoMaximoDescricao)
                .IsRequired(false);

            builder.Property(oferta => oferta.ProdutoId)
                .HasColumnName("Produto_Id")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(oferta => oferta.PrecoPromocional)
                .HasColumnName("Preco_Promocional")
                .HasConversion(new DecimalToCentsConverter())
                .HasColumnType("INTEGER")
                .IsRequired();

            builder.Property(oferta => oferta.InicioUtc)
                .HasColumnName("Inicio")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Property(oferta => oferta.FimUtc)
                .HasColumnName("Fim")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Property(oferta => oferta.QuantidadeLimite)
                .HasColumnName("Quantidade_Limite_Milesimos")
                .HasConversion(new DecimalToMilesimosConverter())
                .HasColumnType("INTEGER")
                .IsRequired(false);

            // Atualizada somente pela reserva atômica do repositório, nunca pelo Update da entidade.
            builder.Property(oferta => oferta.QuantidadeVendida)
                .HasColumnName("Quantidade_Vendida_Milesimos")
                .HasConversion(new DecimalToMilesimosConverter())
                .HasColumnType("INTEGER")
                .IsRequired()
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

            builder.Property(oferta => oferta.LimitePorCliente)
                .HasColumnName("Limite_Por_Cliente_Milesimos")
                .HasConversion(new DecimalToMilesimosConverter())
                .HasColumnType("INTEGER")
                .IsRequired(false);

            builder.Property(oferta => oferta.Cancelada)
                .HasColumnName("Cancelada")
                .IsRequired();

            builder.Property(oferta => oferta.DataCancelamento)
                .HasColumnName("Data_Cancelamento")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired(false);

            builder.Property(oferta => oferta.DataCriacao)
                .HasColumnName("Data_Criacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Property(oferta => oferta.DataAtualizacao)
                .HasColumnName("Data_Atualizacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired(false);

            builder.Ignore(oferta => oferta.QuantidadeRestante);

            builder.ConfigurarAutoria();

            builder.HasOne<Produto>()
                .WithMany()
                .HasForeignKey(oferta => oferta.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Busca das ofertas vigentes de um produto e verificação de conflito de período.
            builder.HasIndex(oferta => new { oferta.ProdutoId, oferta.InicioUtc, oferta.FimUtc })
                .HasDatabaseName("IX_Ofertas_Produto_Id_Inicio_Fim");

            builder.HasIndex(oferta => oferta.InicioUtc)
                .HasDatabaseName("IX_Ofertas_Inicio");
        }
    }
}
