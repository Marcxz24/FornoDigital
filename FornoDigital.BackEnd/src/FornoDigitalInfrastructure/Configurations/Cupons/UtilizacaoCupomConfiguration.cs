using FornoDigitalDomain.Entities.Clientes;
using FornoDigitalDomain.Entities.Cupons;
using FornoDigitalDomain.Entities.Vendas;
using FornoDigitalInfrastructure.Configurations.Comum;
using FornoDigitalInfrastructure.Configurations.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FornoDigitalInfrastructure.Configurations.Cupons
{
    /// <summary>
    /// Mapeia <see cref="UtilizacaoCupom"/> para a tabela <c>Utilizacoes_Cupom</c>.
    /// </summary>
    public sealed class UtilizacaoCupomConfiguration : IEntityTypeConfiguration<UtilizacaoCupom>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<UtilizacaoCupom> builder)
        {
            builder.ToTable("Utilizacoes_Cupom");

            builder.HasKey(utilizacao => utilizacao.Id);

            builder.Property(utilizacao => utilizacao.Id)
                .HasColumnName("Id")
                .HasColumnType("TEXT");

            builder.Property(utilizacao => utilizacao.CupomId)
                .HasColumnName("Cupom_Id")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(utilizacao => utilizacao.VendaId)
                .HasColumnName("Venda_Id")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(utilizacao => utilizacao.ClienteId)
                .HasColumnName("Cliente_Id")
                .HasColumnType("TEXT")
                .IsRequired(false);

            builder.Property(utilizacao => utilizacao.ValorDesconto)
                .HasColumnName("Valor_Desconto")
                .HasConversion(new DecimalToCentsConverter())
                .HasColumnType("INTEGER")
                .IsRequired();

            builder.Property(utilizacao => utilizacao.DataCriacao)
                .HasColumnName("Data_Criacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Ignore(utilizacao => utilizacao.DataAtualizacao);

            builder.ConfigurarAutoria(registrarAtualizacao: false);

            builder.HasOne<Cupom>()
                .WithMany()
                .HasForeignKey(utilizacao => utilizacao.CupomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Venda>()
                .WithMany()
                .HasForeignKey(utilizacao => utilizacao.VendaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(utilizacao => utilizacao.ClienteId)
                .OnDelete(DeleteBehavior.SetNull);

            // Uma venda usa no máximo um cupom.
            builder.HasIndex(utilizacao => utilizacao.VendaId)
                .IsUnique()
                .HasDatabaseName("IX_Utilizacoes_Cupom_Venda_Id");

            // Histórico do cupom e contagem de usos por cliente.
            builder.HasIndex(utilizacao => new { utilizacao.CupomId, utilizacao.ClienteId })
                .HasDatabaseName("IX_Utilizacoes_Cupom_Cupom_Id_Cliente_Id");
        }
    }
}
