using FornoDigitalInfrastructure.Configurations.Comum;
using FornoDigitalDomain.Entities.Funcionarios;
using FornoDigitalInfrastructure.Identidade;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FornoDigitalInfrastructure.Configurations.Identidade
{
    /// <summary>
    /// Complementa o mapeamento padrão do Identity (tabela <c>AspNetUsers</c>)
    /// com o vínculo da conta ao funcionário.
    /// </summary>
    public sealed class UsuarioAplicacaoConfiguration : IEntityTypeConfiguration<UsuarioAplicacao>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<UsuarioAplicacao> builder)
        {
            builder.Property(usuario => usuario.FuncionarioId)
                .HasColumnName("Funcionario_Id")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(usuario => usuario.DeveTrocarSenha)
                .HasColumnName("Deve_Trocar_Senha")
                .IsRequired();

            // Cada funcionário possui no máximo uma conta de acesso.
            builder.HasIndex(usuario => usuario.FuncionarioId)
                .IsUnique()
                .HasDatabaseName("IX_AspNetUsers_Funcionario_Id");

            // Restrict impede apagar um funcionário que possui conta.
            builder.HasOne<Funcionario>()
                .WithOne()
                .HasForeignKey<UsuarioAplicacao>(usuario => usuario.FuncionarioId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}