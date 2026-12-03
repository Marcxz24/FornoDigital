using FornoDigitalDomain.Entities.Ofertas;
using FornoDigitalDomain.Repositories.Ofertas;
using FornoDigitalInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Ofertas
{
    /// <summary>
    /// Implementa a gravação e as consultas de ofertas usadas pelas regras de venda.
    /// </summary>
    public sealed class OfertaRepository : IOfertaRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório com o contexto do banco de dados.
        /// </summary>
        public OfertaRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public Task<Oferta?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _context.Ofertas.FirstOrDefaultAsync(oferta => oferta.Id == id, cancellationToken);

        /// <inheritdoc />
        public async Task AdicionarAsync(Oferta oferta, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(oferta);

            await _context.Ofertas.AddAsync(oferta, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task AtualizarAsync(Oferta oferta, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(oferta);

            _context.Ofertas.Update(oferta);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public Task<bool> ExisteConflitoAsync(
            Guid produtoId,
            DateTime inicioUtc,
            DateTime fimUtc,
            Guid? ignorarOfertaId,
            CancellationToken cancellationToken = default)
        {
            // Dois períodos se sobrepõem quando cada um começa antes de o outro terminar.
            return _context.Ofertas.AnyAsync(
                oferta => oferta.ProdutoId == produtoId
                    && !oferta.Cancelada
                    && oferta.InicioUtc < fimUtc
                    && oferta.FimUtc > inicioUtc
                    && (ignorarOfertaId == null || oferta.Id != ignorarOfertaId),
                cancellationToken);
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<Oferta>> ObterVigentesAsync(
            IReadOnlyCollection<Guid> produtoIds,
            DateTime agoraUtc,
            CancellationToken cancellationToken = default)
        {
            if (produtoIds.Count == 0)
            {
                return Array.Empty<Oferta>();
            }

            var ofertas = await _context.Ofertas
                .AsNoTracking()
                .Where(oferta => produtoIds.Contains(oferta.ProdutoId)
                    && !oferta.Cancelada
                    && oferta.InicioUtc <= agoraUtc
                    && oferta.FimUtc > agoraUtc)
                .ToListAsync(cancellationToken);

            // Esgotadas ficam de fora; a regra é a mesma da entidade.
            return ofertas
                .Where(oferta => oferta.ObterSituacao(agoraUtc) == FornoDigitalDomain.Enums.Ofertas.SituacaoOferta.Ativa)
                .ToList();
        }

        /// <inheritdoc />
        public async Task<decimal> ObterQuantidadeCompradaPorClienteAsync(
            Guid ofertaId,
            Guid clienteId,
            CancellationToken cancellationToken = default)
        {
            // As quantidades dos itens são gravadas como texto; a soma é feita na memória.
            var quantidades = await (
                    from item in _context.ItensVenda.AsNoTracking()
                    join venda in _context.Vendas.AsNoTracking() on item.VendaId equals venda.Id
                    where item.OfertaId == ofertaId && venda.ClienteId == clienteId
                    select item.Quantidade)
                .ToListAsync(cancellationToken);

            return quantidades.Sum();
        }

        /// <inheritdoc />
        /// <remarks>
        /// Um único <c>UPDATE</c> condicional soma a quantidade somente se a oferta não estiver
        /// cancelada e o limite não for ultrapassado. Quantidades são gravadas em milésimos.
        /// </remarks>
        public async Task<bool> ReservarQuantidadeAsync(
            Guid ofertaId,
            decimal quantidade,
            CancellationToken cancellationToken = default)
        {
            if (quantidade <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade deve ser maior que zero.");
            }

            var milesimos = decimal.ToInt64(quantidade * 1000m);

            // O EF Core grava Guid como texto em maiúsculas no SQLite.
            var id = ofertaId.ToString().ToUpperInvariant();

            var linhasAlteradas = await _context.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE "Ofertas"
                SET "Quantidade_Vendida_Milesimos" = "Quantidade_Vendida_Milesimos" + {milesimos}
                WHERE "Id" = {id}
                  AND "Cancelada" = 0
                  AND ("Quantidade_Limite_Milesimos" IS NULL
                       OR "Quantidade_Vendida_Milesimos" + {milesimos} <= "Quantidade_Limite_Milesimos")
                """, cancellationToken);

            return linhasAlteradas == 1;
        }
    }
}
