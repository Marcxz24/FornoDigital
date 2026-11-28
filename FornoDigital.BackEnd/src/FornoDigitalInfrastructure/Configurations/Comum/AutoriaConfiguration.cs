using FornoDigitalDomain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FornoDigitalInfrastructure.Configurations.Comum
{
    /// <summary>
    /// Mapeia as colunas de autoria herdadas de <see cref="EntityBase"/>
    /// com o mesmo padrão de nomes das demais colunas do banco.
    /// </summary>
    internal static class AutoriaConfiguration
    {
        /// <summary>
        /// Mapeia <c>Criado_Por_Funcionario_Id</c> e, quando a entidade pode ser alterada,
        /// <c>Atualizado_Por_Funcionario_Id</c>. As colunas aceitam nulo porque os registros
        /// anteriores à autenticação não possuem autoria.
        /// </summary>
        /// <param name="builder">Configuração da entidade.</param>
        /// <param name="registrarAtualizacao">
        /// Use <c>false</c> para entidades que não são alteradas depois de criadas (por exemplo, vendas).
        /// </param>
        public static void ConfigurarAutoria<TEntidade>(
            this EntityTypeBuilder<TEntidade> builder,
            bool registrarAtualizacao = true)
            where TEntidade : EntityBase
        {
            builder.Property(entidade => entidade.CriadoPorFuncionarioId)
                .HasColumnName("Criado_Por_Funcionario_Id")
                .HasColumnType("TEXT")
                .IsRequired(false);

            if (registrarAtualizacao)
            {
                builder.Property(entidade => entidade.AtualizadoPorFuncionarioId)
                    .HasColumnName("Atualizado_Por_Funcionario_Id")
                    .HasColumnType("TEXT")
                    .IsRequired(false);
            }
            else
            {
                builder.Ignore(entidade => entidade.AtualizadoPorFuncionarioId);
            }
        }
    }
}