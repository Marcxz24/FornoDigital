using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Ofertas.Comum;
using FornoDigitalApplication.Ofertas.ListarOfertasPaginado;
using FornoDigitalDomain.Entities.Ofertas;
using FornoDigitalDomain.Entities.Produtos;
using FornoDigitalDomain.Enums.Ofertas;
using FornoDigitalInfrastructure.Data;
using FornoDigitalInfrastructure.Repositories.Comum;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Ofertas
{
    /// <summary>
    /// Consultas de leitura das ofertas do dia.
    /// </summary>
    /// <remarks>
    /// O filtro por situação é traduzido para SQL com as mesmas condições de
    /// <see cref="Oferta.CalcularSituacao"/>; a situação devolvida é sempre calculada pela entidade.
    /// </remarks>
    public sealed class OfertaConsultaRepository : IOfertaConsultaRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório com o contexto do banco de dados.
        /// </summary>
        public OfertaConsultaRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<ResultadoPaginado<OfertaDetalhe>> ListarPaginadoAsync(
            ListarOfertasPaginadoQuery query,
            DateTime agoraUtc,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var ofertas = _context.Ofertas.AsNoTracking();

            if (query.ProdutoId is Guid produtoId)
            {
                ofertas = ofertas.Where(oferta => oferta.ProdutoId == produtoId);
            }

            if (query.Situacao is SituacaoOferta situacao)
            {
                ofertas = FiltrarSituacao(ofertas, situacao, agoraUtc);
            }

            var linhas = Juntar(ofertas);

            if (query.Busca is not null)
            {
                var padrao = PadraoBusca.Contem(query.Busca);

                linhas = linhas.Where(linha =>
                    EF.Functions.Like(linha.Oferta.Titulo, padrao, PadraoBusca.CaractereEscape) ||
                    EF.Functions.Like(linha.Produto.Nome, padrao, PadraoBusca.CaractereEscape));
            }

            var totalCount = await linhas.CountAsync(cancellationToken);
            var deslocamento = (long)(query.Page - 1) * query.PageSize;

            if (totalCount == 0 || deslocamento >= totalCount)
            {
                return new ResultadoPaginado<OfertaDetalhe>(Array.Empty<OfertaDetalhe>(), query.Page, query.PageSize, totalCount);
            }

            var crescente = query.Direcao == DirecaoOrdenacao.Asc;

            var ordenadas = query.OrdenarPor switch
            {
                OrdenacaoOferta.Titulo => crescente
                    ? linhas.OrderBy(l => l.Oferta.Titulo).ThenBy(l => l.Oferta.Id)
                    : linhas.OrderByDescending(l => l.Oferta.Titulo).ThenByDescending(l => l.Oferta.Id),
                OrdenacaoOferta.Fim => crescente
                    ? linhas.OrderBy(l => l.Oferta.FimUtc).ThenBy(l => l.Oferta.Id)
                    : linhas.OrderByDescending(l => l.Oferta.FimUtc).ThenByDescending(l => l.Oferta.Id),
                _ => crescente
                    ? linhas.OrderBy(l => l.Oferta.InicioUtc).ThenBy(l => l.Oferta.Id)
                    : linhas.OrderByDescending(l => l.Oferta.InicioUtc).ThenByDescending(l => l.Oferta.Id)
            };

            var pagina = await ordenadas
                .Skip((int)deslocamento)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

            return new ResultadoPaginado<OfertaDetalhe>(
                pagina.Select(linha => Mapear(linha, agoraUtc)).ToList(),
                query.Page,
                query.PageSize,
                totalCount);
        }

        /// <inheritdoc />
        public async Task<OfertaDetalhe?> ObterPorIdAsync(Guid id, DateTime agoraUtc, CancellationToken cancellationToken = default)
        {
            var linha = await Juntar(_context.Ofertas.AsNoTracking().Where(oferta => oferta.Id == id))
                .FirstOrDefaultAsync(cancellationToken);

            return linha is null ? null : Mapear(linha, agoraUtc);
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<OfertaDetalhe>> ListarVigentesAsync(DateTime agoraUtc, CancellationToken cancellationToken = default)
        {
            var linhas = await Juntar(FiltrarSituacao(_context.Ofertas.AsNoTracking(), SituacaoOferta.Ativa, agoraUtc))
                .Where(linha => linha.Produto.Disponivel)
                .OrderBy(linha => linha.Produto.Nome)
                .ToListAsync(cancellationToken);

            return linhas
                .Select(linha => Mapear(linha, agoraUtc))
                // Ofertas cujo preço deixou de ser menor que o do produto não são aplicadas nas vendas.
                .Where(oferta => oferta.PrecoPromocional < oferta.PrecoProduto)
                .ToList();
        }

        private static IQueryable<Oferta> FiltrarSituacao(IQueryable<Oferta> ofertas, SituacaoOferta situacao, DateTime agoraUtc) =>
            situacao switch
            {
                SituacaoOferta.Cancelada => ofertas.Where(o => o.Cancelada),
                SituacaoOferta.Agendada => ofertas.Where(o => !o.Cancelada && o.InicioUtc > agoraUtc),
                SituacaoOferta.Encerrada => ofertas.Where(o => !o.Cancelada && o.InicioUtc <= agoraUtc && o.FimUtc <= agoraUtc),
                SituacaoOferta.Esgotada => ofertas.Where(o => !o.Cancelada && o.InicioUtc <= agoraUtc && o.FimUtc > agoraUtc
                    && o.QuantidadeLimite != null && o.QuantidadeVendida >= o.QuantidadeLimite),
                _ => ofertas.Where(o => !o.Cancelada && o.InicioUtc <= agoraUtc && o.FimUtc > agoraUtc
                    && (o.QuantidadeLimite == null || o.QuantidadeVendida < o.QuantidadeLimite))
            };

        private IQueryable<LinhaOferta> Juntar(IQueryable<Oferta> ofertas) =>
            from oferta in ofertas
            join produto in _context.Produtos.AsNoTracking() on oferta.ProdutoId equals produto.Id
            select new LinhaOferta { Oferta = oferta, Produto = produto };

        private static OfertaDetalhe Mapear(LinhaOferta linha, DateTime agoraUtc) =>
            new(
                linha.Oferta.Id,
                linha.Oferta.Titulo,
                linha.Oferta.Descricao,
                linha.Oferta.ProdutoId,
                linha.Produto.Nome,
                linha.Produto.Preco,
                linha.Oferta.PrecoPromocional,
                linha.Oferta.InicioUtc,
                linha.Oferta.FimUtc,
                linha.Oferta.QuantidadeLimite,
                linha.Oferta.QuantidadeVendida,
                linha.Oferta.LimitePorCliente,
                linha.Oferta.ObterSituacao(agoraUtc),
                linha.Oferta.DataCriacao);

        /// <summary>
        /// Oferta com o produto correspondente.
        /// </summary>
        private sealed class LinhaOferta
        {
            public Oferta Oferta { get; init; } = null!;

            public Produto Produto { get; init; } = null!;
        }
    }
}
