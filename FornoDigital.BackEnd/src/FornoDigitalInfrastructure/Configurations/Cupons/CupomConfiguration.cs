using FornoDigitalDomain.Entities.Cupons;
using FornoDigitalInfrastructure.Configurations.Comum;
using FornoDigitalInfrastructure.Configurations.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FornoDigitalInfrastructure.Configurations.Cupons
{
    /// <summary>
    /// Mapeia <see cref="Cupom"/> para a tabela <c>Cupons</c>.
    /// O código é gravado em maiúsculas e tem índice único.
    /// </summary>
    public sealed class CupomConfiguration : IEntityTypeConfiguration<Cupom>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Cupom> builder)
        {
            builder.ToTable("Cupons");

            builder.HasKey(cupom => cupom.Id);

            builder.Property(cupom => cupom.Id)
                .HasColumnName("Id")
                .HasColumnType("TEXT");

            builder.Property(cupom => cupom.Codigo)
                .HasColumnName("Codigo")
                .HasMaxLength(Cupom.TamanhoMaximoCodigo)
                .IsRequired();

            builder.Property(cupom => cupom.Descricao)
                .HasColumnName("Descricao")
                .HasMaxLength(Cupom.TamanhoMaximoDescricao)
                .IsRequired();

            builder.Property(cupom => cupom.Tipo)
                .HasColumnName("Tipo")
                .HasConversion<int>()
                .IsRequired();

            // Valor fixo em reais ou percentual (ex.: 10,5%). Gravado em centésimos nos dois casos.
            builder.Property(cupom => cupom.Valor)
                .HasColumnName("Valor")
                .HasConversion(new DecimalToCentsConverter())
                .HasColumnType("INTEGER")
                .IsRequired();

            builder.Property(cupom => cupom.ValorMinimoCompra)
                .HasColumnName("Valor_Minimo_Compra")
                .HasConversion(new DecimalToCentsConverter())
                .HasColumnType("INTEGER")
                .IsRequired(false);

            builder.Property(cupom => cupom.DescontoMaximo)
                .HasColumnName("Desconto_Maximo")
                .HasConversion(new DecimalToCentsConverter())
                .HasColumnType("INTEGER")
                .IsRequired(false);

            builder.Property(cupom => cupom.InicioUtc)
                .HasColumnName("Inicio")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Property(cupom => cupom.FimUtc)
                .HasColumnName("Fim")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Property(cupom => cupom.LimiteUtilizacoes)
                .HasColumnName("Limite_Utilizacoes")
                .IsRequired(false);

            builder.Property(cupom => cupom.LimitePorCliente)
                .HasColumnName("Limite_Por_Cliente")
                .IsRequired(false);

            builder.Property(cupom => cupom.Ativo)
                .HasColumnName("Ativo")
                .IsRequired();

            // Atualizada somente pela reserva atômica do repositório, nunca pelo Update da entidade.
            builder.Property(cupom => cupom.QuantidadeUtilizada)
                .HasColumnName("Quantidade_Utilizada")
                .IsRequired()
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

            builder.Property(cupom => cupom.DataCriacao)
                .HasColumnName("Data_Criacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Property(cupom => cupom.DataAtualizacao)
                .HasColumnName("Data_Atualizacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired(false);

            builder.ConfigurarAutoria();

            builder.HasIndex(cupom => cupom.Codigo)
                .IsUnique()
                .HasDatabaseName("IX_Cupons_Codigo");

            builder.HasIndex(cupom => cupom.DataCriacao)
                .HasDatabaseName("IX_Cupons_Data_Criacao");
        }
    }
}
