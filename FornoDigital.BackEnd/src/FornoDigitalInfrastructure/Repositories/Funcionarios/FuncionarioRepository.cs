using FornoDigitalDomain.Entities.Funcionarios;
using FornoDigitalDomain.Repositories.Funcionarios;
using FornoDigitalInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Funcionarios
{
    /// <summary>
    /// Implementa a persistência de funcionários com EF Core e SQLite.
    /// </summary>
    public sealed class FuncionarioRepository : IFuncionarioRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório com o contexto do banco de dados.
        /// </summary>
        public FuncionarioRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public Task<Funcionario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _context.Funcionarios.FirstOrDefaultAsync(funcionario => funcionario.Id == id, cancellationToken);

        /// <inheritdoc />
        public Task<bool> ExisteCpfAsync(
            string cpf,
            Guid? ignorarFuncionarioId = null,
            CancellationToken cancellationToken = default) =>
            _context.Funcionarios.AnyAsync(
                funcionario => funcionario.Cpf == cpf &&
                    (ignorarFuncionarioId == null || funcionario.Id != ignorarFuncionarioId),
                cancellationToken);

        /// <inheritdoc />
        public async Task AdicionarAsync(Funcionario funcionario, CancellationToken cancellationToken = default)
        {
            await _context.Funcionarios.AddAsync(funcionario, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task AtualizarAsync(Funcionario funcionario, CancellationToken cancellationToken = default)
        {
            _context.Funcionarios.Update(funcionario);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}