using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Entities.Vendas;
using FornoDigitalInfrastructure.Configurations.Comum;
using FornoDigitalInfrastructure.Configurations.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FornoDigitalInfrastructure.Configurations.Entregas
{
    /// <summary>
    /// Mapeia <see cref="Entrega"/> para a tabela <c>Entregas</c>.
    /// Cada venda tem no máximo uma entrega, e o endereço é uma cópia própria da entrega.
    /// </summary>
    public sealed class EntregaConfiguration : IEntityTypeConfiguration<Entrega>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Entrega> builder)
        {
            builder.ToTable("Entregas");

            builder.HasKey(entrega => entrega.Id);

            builder.Property(entrega => entrega.Id)
                .HasColumnName("Id")
                .HasColumnType("TEXT");

            builder.Property(entrega => entrega.VendaId)
                .HasColumnName("Venda_Id")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(entrega => entrega.EntregadorId)
                .HasColumnName("Entregador_Id")
                .HasColumnType("TEXT")
                .IsRequired(false);

            builder.Property(entrega => entrega.Status)
                .HasColumnName("Status")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(entrega => entrega.Cep)
                .HasColumnName("Cep")
                .HasMaxLength(8)
                .IsRequired(false);

            builder.Property(entrega => entrega.Rua)
                .HasColumnName("Rua")
                .HasMaxLength(Entrega.TamanhoMaximoRua)
                .IsRequired();

            builder.Property(entrega => entrega.Numero)
                .HasColumnName("Numero")
                .HasMaxLength(Entrega.TamanhoMaximoNumero)
                .IsRequired();

            builder.Property(entrega => entrega.Complemento)
                .HasColumnName("Complemento")
                .HasMaxLength(Entrega.TamanhoMaximoComplemento)
                .IsRequired(false);

            builder.Property(entrega => entrega.Bairro)
                .HasColumnName("Bairro")
                .HasMaxLength(Entrega.TamanhoMaximoBairro)
                .IsRequired();

            builder.Property(entrega => entrega.BairroNormalizado)
                .HasColumnName("Bairro_Normalizado")
                .HasMaxLength(Entrega.TamanhoMaximoBairro)
                .IsRequired();

            builder.Property(entrega => entrega.Cidade)
                .HasColumnName("Cidade")
                .HasMaxLength(Entrega.TamanhoMaximoCidade)
                .IsRequired();

            builder.Property(entrega => entrega.Referencia)
                .HasColumnName("Referencia")
                .HasMaxLength(Entrega.TamanhoMaximoReferencia)
                .IsRequired(false);

            builder.Property(entrega => entrega.TelefoneContato)
                .HasColumnName("Telefone_Contato")
                .HasMaxLength(Entrega.TamanhoMaximoTelefone)
                .IsRequired();

            builder.Property(entrega => entrega.Observacoes)
                .HasColumnName("Observacoes")
                .HasMaxLength(Entrega.TamanhoMaximoObservacoes)
                .IsRequired(false);

            builder.Property(entrega => entrega.DataInicio)
                .HasColumnName("Data_Inicio")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired(false);

            builder.Property(entrega => entrega.DataConclusao)
                .HasColumnName("Data_Conclusao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired(false);

            builder.Property(entrega => entrega.DataCancelamento)
                .HasColumnName("Data_Cancelamento")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired(false);

            builder.Property(entrega => entrega.MotivoCancelamento)
                .HasColumnName("Motivo_Cancelamento")
                .HasMaxLength(Entrega.TamanhoMaximoMotivo)
                .IsRequired(false);

            builder.Property(entrega => entrega.DataCriacao)
                .HasColumnName("Data_Criacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Property(entrega => entrega.DataAtualizacao)
                .HasColumnName("Data_Atualizacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired(false);

            builder.ConfigurarAutoria();

            builder.HasOne<Venda>()
                .WithMany()
                .HasForeignKey(entrega => entrega.VendaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Entregador>()
                .WithMany()
                .HasForeignKey(entrega => entrega.EntregadorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Uma venda gera no máximo uma entrega.
            builder.HasIndex(entrega => entrega.VendaId)
                .IsUnique()
                .HasDatabaseName("IX_Entregas_Venda_Id");

            // Listagem padrão (mais recentes primeiro) e filtros mais usados.
            builder.HasIndex(entrega => new { entrega.Status, entrega.DataCriacao })
                .HasDatabaseName("IX_Entregas_Status_Data_Criacao");

            builder.HasIndex(entrega => entrega.DataCriacao)
                .HasDatabaseName("IX_Entregas_Data_Criacao");

            builder.HasIndex(entrega => entrega.BairroNormalizado)
                .HasDatabaseName("IX_Entregas_Bairro_Normalizado");

            builder.HasIndex(entrega => entrega.EntregadorId)
                .HasDatabaseName("IX_Entregas_Entregador_Id");
        }
    }
}
