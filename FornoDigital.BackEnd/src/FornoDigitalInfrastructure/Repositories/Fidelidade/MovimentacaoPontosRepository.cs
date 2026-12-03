using FornoDigitalDomain.Entities.Fidelidade;
using FornoDigitalDomain.Repositories.Fidelidade;
using FornoDigitalInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Fidelidade
{
    /// <summary>
    /// Grava movimentações de pontos e mantém o saldo do cliente consistente.
    /// </summary>
    public sealed class MovimentacaoPontosRepository : IMovimentacaoPontosRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório com o contexto do banco de dados.
        /// </summary>
        public MovimentacaoPontosRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        /// <remarks>
        /// O saldo é alterado por um único <c>UPDATE</c> condicional
        /// (<c>Saldo_Pontos + pontos &gt;= 0</c>): duas operações simultâneas nunca deixam o saldo negativo.
        /// Se não houver transação aberta, uma é criada para gravar saldo e movimentação juntos.
        /// </remarks>
        public async Task<bool> RegistrarAsync(MovimentacaoPontos movimentacao, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(movimentacao);

            if (_context.Database.CurrentTransaction is not null)
            {
                return await GravarAsync(movimentacao, cancellationToken);
            }

            await using var transacao = await _context.Database.BeginTransactionAsync(cancellationToken);

            var gravado = await GravarAsync(movimentacao, cancellationToken);

            if (gravado)
            {
                await transacao.CommitAsync(cancellationToken);
            }

            return gravado;
        }

        private async Task<bool> GravarAsync(MovimentacaoPontos movimentacao, CancellationToken cancellationToken)
        {
            var clienteId = movimentacao.ClienteId;
            var pontos = movimentacao.Pontos;

            var linhasAlteradas = await _context.Clientes
                .Where(cliente => cliente.Id == clienteId && cliente.SaldoPontos + pontos >= 0)
                .ExecuteUpdateAsync(
                    atualizacao => atualizacao.SetProperty(cliente => cliente.SaldoPontos, cliente => cliente.SaldoPontos + pontos),
                    cancellationToken);

            if (linhasAlteradas == 0)
            {
                return false;
            }

            await _context.MovimentacoesPontos.AddAsync(movimentacao, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
