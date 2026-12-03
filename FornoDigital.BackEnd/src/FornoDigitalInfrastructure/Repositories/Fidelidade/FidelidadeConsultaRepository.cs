using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Fidelidade.Comum;
using FornoDigitalApplication.Fidelidade.ListarClientesFidelidade;
using FornoDigitalApplication.Fidelidade.ObterExtratoFidelidade;
using FornoDigitalDomain.Entities.Clientes;
using FornoDigitalInfrastructure.Data;
using FornoDigitalInfrastructure.Repositories.Comum;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Fidelidade
{
    /// <summary>
    /// Consultas de leitura do programa de fidelidade.
    /// </summary>
    public sealed class FidelidadeConsultaRepository : IFidelidadeConsultaRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório com o contexto do banco de dados.
        /// </summary>
        public FidelidadeConsultaRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<ResultadoPaginado<ClienteFidelidadeItem>> ListarClientesAsync(
            ListarClientesFidelidadeQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var clientes = AplicarBusca(_context.Clientes.AsNoTracking(), query.Busca);

            if (query.SomenteComSaldo)
            {
                clientes = clientes.Where(cliente => cliente.SaldoPontos > 0);
            }

            var totalCount = await clientes.CountAsync(cancellationToken);
            var deslocamento = (long)(query.Page - 1) * query.PageSize;

            if (totalCount == 0 || deslocamento >= totalCount)
            {
                return new ResultadoPaginado<ClienteFidelidadeItem>(
                    Array.Empty<ClienteFidelidadeItem>(), query.Page, query.PageSize, totalCount);
            }

            var crescente = query.Direcao == DirecaoOrdenacao.Asc;

            var ordenados = query.OrdenarPor == OrdenacaoClienteFidelidade.Nome
                ? (crescente
                    ? clientes.OrderBy(c => c.Nome).ThenBy(c => c.Id)
                    : clientes.OrderByDescending(c => c.Nome).ThenByDescending(c => c.Id))
                : (crescente
                    ? clientes.OrderBy(c => c.SaldoPontos).ThenBy(c => c.Nome).ThenBy(c => c.Id)
                    : clientes.OrderByDescending(c => c.SaldoPontos).ThenBy(c => c.Nome).ThenBy(c => c.Id));

            var itens = await ordenados
                .Skip((int)deslocamento)
                .Take(query.PageSize)
                .Select(cliente => new ClienteFidelidadeItem(
                    cliente.Id,
                    cliente.Nome,
                    cliente.Cpf,
                    cliente.Telefone,
                    cliente.SaldoPontos))
                .ToListAsync(cancellationToken);

            return new ResultadoPaginado<ClienteFidelidadeItem>(itens, query.Page, query.PageSize, totalCount);
        }

        /// <inheritdoc />
        public Task<ClienteFidelidadeItem?> ObterClienteAsync(Guid clienteId, CancellationToken cancellationToken = default) =>
            _context.Clientes
                .AsNoTracking()
                .Where(cliente => cliente.Id == clienteId)
                .Select(cliente => new ClienteFidelidadeItem(
                    cliente.Id,
                    cliente.Nome,
                    cliente.Cpf,
                    cliente.Telefone,
                    cliente.SaldoPontos))
                .FirstOrDefaultAsync(cancellationToken);

        /// <inheritdoc />
        public async Task<ResultadoPaginado<MovimentacaoPontosItem>> ListarMovimentacoesAsync(
            Guid clienteId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var movimentacoes = _context.MovimentacoesPontos
                .AsNoTracking()
                .Where(movimentacao => movimentacao.ClienteId == clienteId);

            var totalCount = await movimentacoes.CountAsync(cancellationToken);
            var deslocamento = (long)(page - 1) * pageSize;

            if (totalCount == 0 || deslocamento >= totalCount)
            {
                return new ResultadoPaginado<MovimentacaoPontosItem>(
                    Array.Empty<MovimentacaoPontosItem>(), page, pageSize, totalCount);
            }

            var itens = await (
                    from movimentacao in movimentacoes
                        .OrderByDescending(m => m.DataCriacao)
                        .ThenByDescending(m => m.Id)
                        .Skip((int)deslocamento)
                        .Take(pageSize)
                    join funcionario in _context.Funcionarios.AsNoTracking()
                        on movimentacao.CriadoPorFuncionarioId equals (Guid?)funcionario.Id into funcionarios
                    from funcionario in funcionarios.DefaultIfEmpty()
                    select new MovimentacaoPontosItem(
                        movimentacao.Id,
                        movimentacao.Tipo,
                        movimentacao.Pontos,
                        movimentacao.Descricao,
                        movimentacao.VendaId,
                        movimentacao.Justificativa,
                        funcionario != null ? funcionario.Nome : null,
                        movimentacao.DataCriacao))
                .ToListAsync(cancellationToken);

            // O join pode alterar a ordem; garante a ordem do extrato.
            itens = itens
                .OrderByDescending(item => item.DataCriacao)
                .ThenByDescending(item => item.Id)
                .ToList();

            return new ResultadoPaginado<MovimentacaoPontosItem>(itens, page, pageSize, totalCount);
        }

        private static IQueryable<Cliente> AplicarBusca(IQueryable<Cliente> clientes, string? busca)
        {
            if (busca is null)
            {
                return clientes;
            }

            var padraoTexto = PadraoBusca.Contem(busca);
            var digitos = PadraoBusca.ObterDigitos(busca);

            if (digitos.Length == 0)
            {
                return clientes.Where(cliente => EF.Functions.Like(cliente.Nome, padraoTexto, PadraoBusca.CaractereEscape));
            }

            var padraoDigitos = $"%{digitos}%";

            return clientes.Where(cliente =>
                EF.Functions.Like(cliente.Nome, padraoTexto, PadraoBusca.CaractereEscape) ||
                (cliente.Cpf != null && EF.Functions.Like(cliente.Cpf, padraoDigitos)) ||
                (cliente.Telefone != null && EF.Functions.Like(cliente.Telefone, padraoDigitos)));
        }
    }
}
