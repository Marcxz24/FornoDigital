using FornoDigitalApplication.Common.Transacoes;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Data.Transacoes
{
    /// <summary>
    /// Implementa <see cref="IUnidadeDeTrabalho"/> com uma transação do EF Core.
    /// No SQLite, a transação começa com <c>BEGIN IMMEDIATE</c>: enquanto ela estiver aberta,
    /// nenhuma outra gravação acontece, o que torna seguras as leituras de saldo e limites feitas dentro dela.
    /// </summary>
    public sealed class UnidadeDeTrabalho : IUnidadeDeTrabalho
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa a unidade de trabalho com o contexto da requisição.
        /// </summary>
        public UnidadeDeTrabalho(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<T> ExecutarEmTransacaoAsync<T>(Func<Task<T>> operacao, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(operacao);

            // Já existe uma transação aberta: participa dela, e quem a abriu decide o commit.
            if (_context.Database.CurrentTransaction is not null)
            {
                return await operacao();
            }

            await using var transacao = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var resultado = await operacao();
                await transacao.CommitAsync(cancellationToken);
                return resultado;
            }
            catch
            {
                await transacao.RollbackAsync(CancellationToken.None);

                // Descarta as entidades rastreadas com valores que não foram gravados.
                _context.ChangeTracker.Clear();
                throw;
            }
        }

        /// <inheritdoc />
        public Task ExecutarEmTransacaoAsync(Func<Task> operacao, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(operacao);

            return ExecutarEmTransacaoAsync(async () =>
            {
                await operacao();
                return true;
            }, cancellationToken);
        }
    }
}
