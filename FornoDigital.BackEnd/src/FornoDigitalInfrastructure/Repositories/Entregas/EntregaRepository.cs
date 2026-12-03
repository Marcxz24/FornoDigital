using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Repositories.Entregas;
using FornoDigitalInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Entregas
{
    /// <summary>
    /// Implementa a gravação de entregas com EF Core.
    /// </summary>
    public sealed class EntregaRepository : IEntregaRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório com o contexto do banco de dados.
        /// </summary>
        public EntregaRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public Task<Entrega?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _context.Entregas.FirstOrDefaultAsync(entrega => entrega.Id == id, cancellationToken);

        /// <inheritdoc />
        public Task<Entrega?> ObterPorVendaAsync(Guid vendaId, CancellationToken cancellationToken = default) =>
            _context.Entregas.AsNoTracking().FirstOrDefaultAsync(entrega => entrega.VendaId == vendaId, cancellationToken);

        /// <inheritdoc />
        public async Task AdicionarAsync(Entrega entrega, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(entrega);

            await _context.Entregas.AddAsync(entrega, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task AtualizarAsync(Entrega entrega, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(entrega);

            _context.Entregas.Update(entrega);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
