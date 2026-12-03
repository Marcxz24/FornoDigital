using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Repositories.Entregas;
using FornoDigitalInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Entregas
{
    /// <summary>
    /// Implementa a gravação e a consulta de entregadores com EF Core.
    /// </summary>
    public sealed class EntregadorRepository : IEntregadorRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório com o contexto do banco de dados.
        /// </summary>
        public EntregadorRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public Task<Entregador?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _context.Entregadores.FirstOrDefaultAsync(entregador => entregador.Id == id, cancellationToken);

        /// <inheritdoc />
        public async Task<IReadOnlyList<Entregador>> ListarAsync(bool somenteAtivos, CancellationToken cancellationToken = default)
        {
            var consulta = _context.Entregadores.AsNoTracking();

            if (somenteAtivos)
            {
                consulta = consulta.Where(entregador => entregador.Ativo);
            }

            return await consulta
                .OrderBy(entregador => entregador.Nome)
                .ThenBy(entregador => entregador.Id)
                .ToListAsync(cancellationToken);
        }

        /// <inheritdoc />
        public Task<bool> ExisteNomeAsync(string nome, Guid? ignorarId = null, CancellationToken cancellationToken = default)
        {
            var nomeComparacao = nome.Trim().ToUpper();

            return _context.Entregadores.AnyAsync(
                entregador => entregador.Nome.ToUpper() == nomeComparacao
                    && (ignorarId == null || entregador.Id != ignorarId),
                cancellationToken);
        }

        /// <inheritdoc />
        public async Task AdicionarAsync(Entregador entregador, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(entregador);

            await _context.Entregadores.AddAsync(entregador, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task AtualizarAsync(Entregador entregador, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(entregador);

            _context.Entregadores.Update(entregador);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
