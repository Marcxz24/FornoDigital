using FornoDigitalDomain.Entities.Cupons;
using FornoDigitalDomain.Repositories.Cupons;
using FornoDigitalInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Cupons
{
    /// <summary>
    /// Implementa a gravação de cupons e o controle atômico das utilizações.
    /// </summary>
    public sealed class CupomRepository : ICupomRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório com o contexto do banco de dados.
        /// </summary>
        public CupomRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public Task<Cupom?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            _context.Cupons.FirstOrDefaultAsync(cupom => cupom.Id == id, cancellationToken);

        /// <inheritdoc />
        public Task<Cupom?> ObterPorCodigoAsync(string codigoNormalizado, CancellationToken cancellationToken = default) =>
            _context.Cupons.AsNoTracking().FirstOrDefaultAsync(cupom => cupom.Codigo == codigoNormalizado, cancellationToken);

        /// <inheritdoc />
        public Task<bool> ExisteCodigoAsync(string codigoNormalizado, CancellationToken cancellationToken = default) =>
            _context.Cupons.AnyAsync(cupom => cupom.Codigo == codigoNormalizado, cancellationToken);

        /// <inheritdoc />
        public async Task AdicionarAsync(Cupom cupom, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(cupom);

            await _context.Cupons.AddAsync(cupom, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task AtualizarAsync(Cupom cupom, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(cupom);

            _context.Cupons.Update(cupom);
            await _context.SaveChangesAsync(cancellationToken);
        }

        /// <inheritdoc />
        public Task<int> ContarUtilizacoesDoClienteAsync(Guid cupomId, Guid clienteId, CancellationToken cancellationToken = default) =>
            _context.UtilizacoesCupom.CountAsync(
                utilizacao => utilizacao.CupomId == cupomId && utilizacao.ClienteId == clienteId,
                cancellationToken);

        /// <inheritdoc />
        /// <remarks>
        /// Um único <c>UPDATE</c> condicional incrementa o contador somente enquanto o limite
        /// global não foi atingido: dois caixas usando o último cupom ao mesmo tempo não passam do limite.
        /// </remarks>
        public async Task<bool> ReservarUtilizacaoAsync(Guid cupomId, CancellationToken cancellationToken = default)
        {
            var linhasAlteradas = await _context.Cupons
                .Where(cupom => cupom.Id == cupomId
                    && cupom.Ativo
                    && (cupom.LimiteUtilizacoes == null || cupom.QuantidadeUtilizada < cupom.LimiteUtilizacoes))
                .ExecuteUpdateAsync(
                    atualizacao => atualizacao.SetProperty(cupom => cupom.QuantidadeUtilizada, cupom => cupom.QuantidadeUtilizada + 1),
                    cancellationToken);

            return linhasAlteradas == 1;
        }

        /// <inheritdoc />
        public async Task AdicionarUtilizacaoAsync(UtilizacaoCupom utilizacao, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(utilizacao);

            await _context.UtilizacoesCupom.AddAsync(utilizacao, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
