using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Entregas.Comum;
using FornoDigitalApplication.Entregas.ListarEntregasPaginado;
using FornoDigitalApplication.Entregas.ObterResumoEntregas;
using FornoDigitalDomain.Entities.Clientes;
using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Entities.Vendas;
using FornoDigitalDomain.Enums.Entregas;
using FornoDigitalInfrastructure.Data;
using FornoDigitalInfrastructure.Repositories.Comum;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Entregas
{
    /// <summary>
    /// Consultas de leitura de entregas. Filtros, ordenação, paginação e agrupamentos rodam no banco.
    /// </summary>
    public sealed class EntregaConsultaRepository : IEntregaConsultaRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório com o contexto do banco de dados.
        /// </summary>
        public EntregaConsultaRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<ResultadoPaginado<EntregaDetalhe>> ListarPaginadoAsync(
            ListarEntregasPaginadoQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var entregas = AplicarFiltros(_context.Entregas.AsNoTracking(), query.Status, query.Bairro,
                query.EntregadorId, query.SemEntregador, query.DataInicioUtc, query.DataFimUtc);

            var linhas = Juntar(entregas);

            if (query.ClienteId is Guid clienteId)
            {
                linhas = linhas.Where(linha => linha.Venda.ClienteId == clienteId);
            }

            linhas = AplicarBusca(linhas, query.Busca);

            var totalCount = await linhas.CountAsync(cancellationToken);
            var deslocamento = (long)(query.Page - 1) * query.PageSize;

            if (totalCount == 0 || deslocamento >= totalCount)
            {
                return new ResultadoPaginado<EntregaDetalhe>(Array.Empty<EntregaDetalhe>(), query.Page, query.PageSize, totalCount);
            }

            var itens = await Projetar(Ordenar(linhas, query.OrdenarPor, query.Direcao)
                    .Skip((int)deslocamento)
                    .Take(query.PageSize))
                .ToListAsync(cancellationToken);

            return new ResultadoPaginado<EntregaDetalhe>(itens, query.Page, query.PageSize, totalCount);
        }

        /// <inheritdoc />
        public Task<EntregaDetalhe?> ObterPorVendaAsync(Guid vendaId, CancellationToken cancellationToken = default) =>
            Projetar(Juntar(_context.Entregas.AsNoTracking().Where(entrega => entrega.VendaId == vendaId)))
                .FirstOrDefaultAsync(cancellationToken);

        /// <inheritdoc />
        public Task<EntregaDetalhe?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Projetar(Juntar(_context.Entregas.AsNoTracking().Where(entrega => entrega.Id == id)))
                .FirstOrDefaultAsync(cancellationToken);

        /// <inheritdoc />
        public async Task<IReadOnlyList<ResumoEntregasGrupo>> ResumirPorBairroAsync(
            ObterResumoEntregasQuery query,
            CancellationToken cancellationToken = default)
        {
            var entregas = AplicarFiltros(_context.Entregas.AsNoTracking(), null, null, null, false, query.DataInicioUtc, query.DataFimUtc);

            // Agrupa pelo bairro normalizado: "Centro", "centro" e "Céntro" contam juntos.
            var grupos = await entregas
                .GroupBy(entrega => entrega.BairroNormalizado)
                .Select(grupo => new
                {
                    Chave = grupo.Key,
                    Nome = grupo.Max(entrega => entrega.Bairro),
                    Total = grupo.Count(),
                    Pendentes = grupo.Count(entrega => entrega.Status == StatusEntrega.Pendente),
                    EmAndamento = grupo.Count(entrega => entrega.Status == StatusEntrega.EmAndamento),
                    Concluidas = grupo.Count(entrega => entrega.Status == StatusEntrega.Concluida),
                    Canceladas = grupo.Count(entrega => entrega.Status == StatusEntrega.Cancelada)
                })
                .ToListAsync(cancellationToken);

            return grupos
                .Select(grupo => new ResumoEntregasGrupo(
                    grupo.Chave,
                    grupo.Nome ?? grupo.Chave,
                    grupo.Total,
                    grupo.Pendentes,
                    grupo.EmAndamento,
                    grupo.Concluidas,
                    grupo.Canceladas))
                .OrderByDescending(grupo => grupo.Total)
                .ThenBy(grupo => grupo.Nome)
                .ToList();
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<ResumoEntregasGrupo>> ResumirPorEntregadorAsync(
            ObterResumoEntregasQuery query,
            CancellationToken cancellationToken = default)
        {
            var entregas = AplicarFiltros(_context.Entregas.AsNoTracking(), null, null, null, false, query.DataInicioUtc, query.DataFimUtc);

            var grupos = await entregas
                .GroupBy(entrega => entrega.EntregadorId)
                .Select(grupo => new
                {
                    EntregadorId = grupo.Key,
                    Total = grupo.Count(),
                    Pendentes = grupo.Count(entrega => entrega.Status == StatusEntrega.Pendente),
                    EmAndamento = grupo.Count(entrega => entrega.Status == StatusEntrega.EmAndamento),
                    Concluidas = grupo.Count(entrega => entrega.Status == StatusEntrega.Concluida),
                    Canceladas = grupo.Count(entrega => entrega.Status == StatusEntrega.Cancelada)
                })
                .ToListAsync(cancellationToken);

            var ids = grupos.Where(grupo => grupo.EntregadorId != null).Select(grupo => grupo.EntregadorId!.Value).ToList();

            var nomes = await _context.Entregadores
                .AsNoTracking()
                .Where(entregador => ids.Contains(entregador.Id))
                .ToDictionaryAsync(entregador => entregador.Id, entregador => entregador.Nome, cancellationToken);

            return grupos
                .Select(grupo => new ResumoEntregasGrupo(
                    grupo.EntregadorId?.ToString() ?? string.Empty,
                    grupo.EntregadorId is Guid id && nomes.TryGetValue(id, out var nome) ? nome : "Sem entregador",
                    grupo.Total,
                    grupo.Pendentes,
                    grupo.EmAndamento,
                    grupo.Concluidas,
                    grupo.Canceladas))
                .OrderByDescending(grupo => grupo.Total)
                .ThenBy(grupo => grupo.Nome)
                .ToList();
        }

        private static IQueryable<Entrega> AplicarFiltros(
            IQueryable<Entrega> entregas,
            StatusEntrega? status,
            string? bairroNormalizado,
            Guid? entregadorId,
            bool semEntregador,
            DateTime? inicioUtc,
            DateTime? fimUtc)
        {
            if (status is StatusEntrega statusFiltro)
            {
                entregas = entregas.Where(entrega => entrega.Status == statusFiltro);
            }

            if (bairroNormalizado is not null)
            {
                entregas = entregas.Where(entrega => entrega.BairroNormalizado == bairroNormalizado);
            }

            if (semEntregador)
            {
                entregas = entregas.Where(entrega => entrega.EntregadorId == null);
            }
            else if (entregadorId is Guid idEntregador)
            {
                entregas = entregas.Where(entrega => entrega.EntregadorId == idEntregador);
            }

            if (inicioUtc is DateTime inicio)
            {
                entregas = entregas.Where(entrega => entrega.DataCriacao >= inicio);
            }

            if (fimUtc is DateTime fim)
            {
                entregas = entregas.Where(entrega => entrega.DataCriacao < fim);
            }

            return entregas;
        }

        private IQueryable<LinhaEntrega> Juntar(IQueryable<Entrega> entregas) =>
            from entrega in entregas
            join venda in _context.Vendas on entrega.VendaId equals venda.Id
            join cliente in _context.Clientes on venda.ClienteId equals (Guid?)cliente.Id into clientes
            from cliente in clientes.DefaultIfEmpty()
            join entregador in _context.Entregadores on entrega.EntregadorId equals (Guid?)entregador.Id into entregadores
            from entregador in entregadores.DefaultIfEmpty()
            select new LinhaEntrega { Entrega = entrega, Venda = venda, Cliente = cliente, Entregador = entregador };

        private static IQueryable<LinhaEntrega> AplicarBusca(IQueryable<LinhaEntrega> linhas, string? busca)
        {
            if (busca is null)
            {
                return linhas;
            }

            var padrao = PadraoBusca.Contem(busca);
            var digitos = PadraoBusca.ObterDigitos(busca);
            var padraoDigitos = digitos.Length == 0 ? null : $"%{digitos}%";

            return linhas.Where(linha =>
                (linha.Cliente != null && EF.Functions.Like(linha.Cliente.Nome, padrao, PadraoBusca.CaractereEscape)) ||
                EF.Functions.Like(linha.Entrega.Rua, padrao, PadraoBusca.CaractereEscape) ||
                EF.Functions.Like(linha.Entrega.Bairro, padrao, PadraoBusca.CaractereEscape) ||
                (padraoDigitos != null && EF.Functions.Like(linha.Entrega.TelefoneContato, padraoDigitos)));
        }

        private static IQueryable<LinhaEntrega> Ordenar(
            IQueryable<LinhaEntrega> linhas,
            OrdenacaoEntrega ordenarPor,
            DirecaoOrdenacao direcao)
        {
            var crescente = direcao == DirecaoOrdenacao.Asc;

            return ordenarPor switch
            {
                OrdenacaoEntrega.Bairro => crescente
                    ? linhas.OrderBy(l => l.Entrega.BairroNormalizado).ThenByDescending(l => l.Entrega.DataCriacao).ThenBy(l => l.Entrega.Id)
                    : linhas.OrderByDescending(l => l.Entrega.BairroNormalizado).ThenByDescending(l => l.Entrega.DataCriacao).ThenBy(l => l.Entrega.Id),

                OrdenacaoEntrega.Status => crescente
                    ? linhas.OrderBy(l => l.Entrega.Status).ThenByDescending(l => l.Entrega.DataCriacao).ThenBy(l => l.Entrega.Id)
                    : linhas.OrderByDescending(l => l.Entrega.Status).ThenByDescending(l => l.Entrega.DataCriacao).ThenBy(l => l.Entrega.Id),

                _ => crescente
                    ? linhas.OrderBy(l => l.Entrega.DataCriacao).ThenBy(l => l.Entrega.Id)
                    : linhas.OrderByDescending(l => l.Entrega.DataCriacao).ThenByDescending(l => l.Entrega.Id)
            };
        }

        private static IQueryable<EntregaDetalhe> Projetar(IQueryable<LinhaEntrega> linhas) =>
            linhas.Select(linha => new EntregaDetalhe(
                linha.Entrega.Id,
                linha.Entrega.VendaId,
                linha.Venda.ClienteId,
                linha.Cliente != null ? linha.Cliente.Nome : null,
                linha.Venda.Total,
                linha.Entrega.Status,
                linha.Entrega.Cep,
                linha.Entrega.Rua,
                linha.Entrega.Numero,
                linha.Entrega.Complemento,
                linha.Entrega.Bairro,
                linha.Entrega.Cidade,
                linha.Entrega.Referencia,
                linha.Entrega.TelefoneContato,
                linha.Entrega.Observacoes,
                linha.Entrega.EntregadorId,
                linha.Entregador != null ? linha.Entregador.Nome : null,
                linha.Entrega.DataCriacao,
                linha.Entrega.DataInicio,
                linha.Entrega.DataConclusao,
                linha.Entrega.DataCancelamento,
                linha.Entrega.MotivoCancelamento));

        /// <summary>
        /// Entrega com a venda, o cliente e o entregador, usada para compor as consultas.
        /// </summary>
        private sealed class LinhaEntrega
        {
            public Entrega Entrega { get; init; } = null!;

            public Venda Venda { get; init; } = null!;

            public Cliente? Cliente { get; init; }

            public Entregador? Entregador { get; init; }
        }
    }
}
