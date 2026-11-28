using FornoDigitalDomain.Entities.Clientes;
using FornoDigitalDomain.Entities.Funcionarios;
using FornoDigitalDomain.Entities.Produtos;
using FornoDigitalDomain.Entities.Vendas;
using FornoDigitalInfrastructure.Configurations.Clientes;
using FornoDigitalInfrastructure.Configurations.Funcionarios;
using FornoDigitalInfrastructure.Configurations.Identidade;
using FornoDigitalInfrastructure.Configurations.Produtos;
using FornoDigitalInfrastructure.Configurations.Vendas;
using FornoDigitalInfrastructure.Identidade;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Data
{
    /// <summary>
    /// Representa a sessão de acesso ao banco de dados do FornoDigital.
    /// Gerencia as entidades e suas operações de persistência usando o Entity Framework Core.
    /// Herda de <see cref="IdentityDbContext{TUser, TRole, TKey}"/> para que as tabelas do
    /// ASP.NET Core Identity (contas, funções e vínculos) fiquem no mesmo banco SQLite.
    /// </summary>
    public class FornoDigitalDbContext
        : IdentityDbContext<UsuarioAplicacao, IdentityRole<Guid>, Guid>
    {
        public FornoDigitalDbContext(
            DbContextOptions<FornoDigitalDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configura primeiro as tabelas do Identity; as configurações abaixo complementam esse mapeamento.
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ClienteConfiguration());
            modelBuilder.ApplyConfiguration(new ProdutoConfiguration());
            modelBuilder.ApplyConfiguration(new VendaConfiguration());
            modelBuilder.ApplyConfiguration(new ItemVendaConfiguration());
            modelBuilder.ApplyConfiguration(new FuncionarioConfiguration());
            modelBuilder.ApplyConfiguration(new UsuarioAplicacaoConfiguration());
        }

        /// <summary>
        /// Representa a coleção de clientes armazenados no banco de dados.
        /// </summary>
        public DbSet<Cliente> Clientes => Set<Cliente>();

        /// <summary>
        /// Representa a coleção de produtos armazenados no banco de dados.
        /// </summary>
        public DbSet<Produto> Produtos => Set<Produto>();

        /// <summary>
        /// Obtém ou define o conjunto de entidades (<see cref="DbSet{TEntity}"/>) correspondente às vendas registradas no sistema.
        /// </summary>
        public DbSet<Venda> Vendas => Set<Venda>();

        /// <summary>
        /// Obtém ou define o conjunto de entidades (<see cref="DbSet{TEntity}"/>) correspondente aos itens individuais vinculados às vendas.
        /// </summary>
        public DbSet<ItemVenda> ItensVenda => Set<ItemVenda>();

        /// <summary>
        /// Representa a coleção de funcionários. As contas de acesso ficam em <c>Users</c> (tabela <c>AspNetUsers</c>).
        /// </summary>
        public DbSet<Funcionario> Funcionarios => Set<Funcionario>();
    }
}