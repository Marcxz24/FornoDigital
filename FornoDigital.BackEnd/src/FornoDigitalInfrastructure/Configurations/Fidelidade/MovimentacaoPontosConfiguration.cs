using FornoDigitalDomain.Entities.Fidelidade;
using FornoDigitalDomain.Entities.Vendas;
using FornoDigitalInfrastructure.Configurations.Comum;
using FornoDigitalInfrastructure.Configurations.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FornoDigitalInfrastructure.Configurations.Fidelidade
{
    /// <summary>
    /// Mapeia <see cref="MovimentacaoPontos"/> para a tabela <c>Movimentacoes_Pontos</c>.
    /// As movimentações não são alteradas nem excluídas: formam o histórico do saldo.
    /// </summary>
    /// <remarks>
    /// O cliente é referenciado sem chave estrangeira de propósito: a exclusão de um cliente
    /// (já existente no sistema) continua funcionando e o histórico de pontos é preservado.
    /// </remarks>
    public sealed class MovimentacaoPontosConfiguration : IEntityTypeConfiguration<MovimentacaoPontos>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<MovimentacaoPontos> builder)
        {
            builder.ToTable("Movimentacoes_Pontos");

            builder.HasKey(movimentacao => movimentacao.Id);

            builder.Property(movimentacao => movimentacao.Id)
                .HasColumnName("Id")
                .HasColumnType("TEXT");

            builder.Property(movimentacao => movimentacao.ClienteId)
                .HasColumnName("Cliente_Id")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(movimentacao => movimentacao.Pontos)
                .HasColumnName("Pontos")
                .IsRequired();

            builder.Property(movimentacao => movimentacao.Tipo)
                .HasColumnName("Tipo")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(movimentacao => movimentacao.Descricao)
                .HasColumnName("Descricao")
                .HasMaxLength(MovimentacaoPontos.TamanhoMaximoDescricao)
                .IsRequired();

            builder.Property(movimentacao => movimentacao.VendaId)
                .HasColumnName("Venda_Id")
                .HasColumnType("TEXT")
                .IsRequired(false);

            builder.Property(movimentacao => movimentacao.Justificativa)
                .HasColumnName("Justificativa")
                .HasMaxLength(MovimentacaoPontos.TamanhoMaximoJustificativa)
                .IsRequired(false);

            builder.Property(movimentacao => movimentacao.DataCriacao)
                .HasColumnName("Data_Criacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Ignore(movimentacao => movimentacao.DataAtualizacao);

            builder.ConfigurarAutoria(registrarAtualizacao: false);

            builder.HasOne<Venda>()
                .WithMany()
                .HasForeignKey(movimentacao => movimentacao.VendaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Extrato do cliente, das mais recentes para as mais antigas.
            builder.HasIndex(movimentacao => new { movimentacao.ClienteId, movimentacao.DataCriacao })
                .HasDatabaseName("IX_Movimentacoes_Pontos_Cliente_Id_Data_Criacao");

            // Impede, no banco, dois acúmulos ou dois resgates para a mesma venda.
            builder.HasIndex(movimentacao => new { movimentacao.VendaId, movimentacao.Tipo })
                .IsUnique()
                .HasFilter("\"Venda_Id\" IS NOT NULL")
                .HasDatabaseName("IX_Movimentacoes_Pontos_Venda_Id_Tipo");
        }
    }
}
