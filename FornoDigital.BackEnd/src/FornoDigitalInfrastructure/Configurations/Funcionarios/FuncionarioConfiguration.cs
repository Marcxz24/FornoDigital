using FornoDigitalDomain.Entities.Funcionarios;
using FornoDigitalInfrastructure.Configurations.Comum;
using FornoDigitalInfrastructure.Configurations.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FornoDigitalInfrastructure.Configurations.Funcionarios
{
    /// <summary>
    /// Mapeia a entidade <see cref="Funcionario"/> para a tabela <c>Funcionarios</c>.
    /// </summary>
    public sealed class FuncionarioConfiguration : IEntityTypeConfiguration<Funcionario>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Funcionario> builder)
        {
            builder.ToTable("Funcionarios");

            builder.HasKey(funcionario => funcionario.Id);

            builder.Property(funcionario => funcionario.Id)
                .HasColumnName("Id")
                .HasColumnType("TEXT");

            builder.Property(funcionario => funcionario.Nome)
                .HasColumnName("Nome")
                .HasMaxLength(Funcionario.TamanhoMaximoNome)
                .IsRequired();

            builder.Property(funcionario => funcionario.Cpf)
                .HasColumnName("Cpf")
                .HasMaxLength(11)
                .IsRequired(false);

            builder.Property(funcionario => funcionario.Telefone)
                .HasColumnName("Telefone")
                .HasMaxLength(Funcionario.TamanhoMaximoTelefone)
                .IsRequired(false);

            builder.Property(funcionario => funcionario.Email)
                .HasColumnName("Email")
                .HasMaxLength(Funcionario.TamanhoMaximoEmail)
                .IsRequired(false);

            builder.Property(funcionario => funcionario.Cargo)
                .HasColumnName("Cargo")
                .HasMaxLength(Funcionario.TamanhoMaximoCargo)
                .IsRequired(false);

            builder.Property(funcionario => funcionario.DataContratacao)
                .HasColumnName("Data_Contratacao")
                .IsRequired(false);

            builder.Property(funcionario => funcionario.Ativo)
                .HasColumnName("Ativo")
                .IsRequired();

            builder.Property(funcionario => funcionario.DataCriacao)
                .HasColumnName("Data_Criacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired();

            builder.Property(funcionario => funcionario.DataAtualizacao)
                .HasColumnName("Data_Atualizacao")
                .HasConversion(new UtcDateTimeConverter())
                .IsRequired(false);

            builder.ConfigurarAutoria();

            // O CPF é opcional, mas não pode se repetir entre funcionários.
            builder.HasIndex(funcionario => funcionario.Cpf)
                .IsUnique()
                .HasDatabaseName("IX_Funcionarios_Cpf");

            // Atende a ordenação padrão da listagem (Nome, com Id como desempate).
            builder.HasIndex(funcionario => new { funcionario.Nome, funcionario.Id })
                .HasDatabaseName("IX_Funcionarios_Nome_Id");
        }
    }
}