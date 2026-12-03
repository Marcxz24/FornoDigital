using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalInfrastructure.Configurations.Comum;
using FornoDigitalInfrastructure.Configurations.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FornoDigitalInfrastructure.Configurations.Entregas
{
    /// <summary>
    /// Mapeia <see cref="Entregador"/> para a tabela <c>Entregadores</c>.
    /// </summary>
    public sealed class EntregadorConfiguration : IEntityTypeConfiguration<Entregador>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Entregador> builder)
        {
            builder.ToTable("Entregadores");

            builder.HasKey(entregador => entregador.Id);

            builder.Property(entregador => entregador.Id)
                .HasColumnName("Id")
                .HasColumnType("TEXT");

            builder.Property(entregador => entregador.Nome)
                .HasColumnName("Nome")
                .HasMaxLength(Entregador.TamanhoMaximoNome)
                .IsRequired();

            builder.Property(entregador => entregador.Telefone)
                .HasColumnName("Telefone")
                .HasMaxLength(Entregador.TamanhoMaximoTelefone)
                .IsRequired(false);

            builder.Property(entregador => entregador.Ativo)
                .HasColumnName("Ativo")
                .IsRequired();

            builder.Property(entregador => entregador.DataCriacao)
                .HasColumnName("Data_Criacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Property(entregador => entregador.DataAtualizacao)
                .HasColumnName("Data_Atualizacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired(false);

            builder.ConfigurarAutoria();

            builder.HasIndex(entregador => entregador.Nome)
                .HasDatabaseName("IX_Entregadores_Nome");
        }
    }
}
