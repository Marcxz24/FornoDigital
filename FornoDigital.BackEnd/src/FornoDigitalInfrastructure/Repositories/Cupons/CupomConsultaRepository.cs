using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Cupons.Comum;
using FornoDigitalApplication.Cupons.ListarCuponsPaginado;
using FornoDigitalDomain.Entities.Cupons;
using FornoDigitalDomain.Enums.Cupons;
using FornoDigitalInfrastructure.Data;
using FornoDigitalInfrastructure.Repositories.Comum;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Cupons
{
    /// <summary>
    /// Consultas de leitura dos cupons e do histórico de utilização.
    /// </summary>
    /// <remarks>
    /// O filtro por situação é traduzido para SQL com as mesmas condições de
    /// <see cref="Cupom.CalcularSituacao"/>; a situação devolvida é sempre calculada pela entidade.
    /// </remarks>
    public sealed class CupomConsultaRepository : ICupomConsultaRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório com o contexto do banco de dados.
        /// </summary>
        public CupomConsultaRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<ResultadoPaginado<CupomDetalhe>> ListarPaginadoAsync(
            ListarCuponsPaginadoQuery query,
            DateTime agoraUtc,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var cupons = _context.Cupons.AsNoTracking();

            if (query.Busca is not null)
            {
                var padrao = PadraoBusca.Contem(query.Busca);

                cupons = cupons.Where(cupom =>
                    EF.Functions.Like(cupom.Codigo, padrao, PadraoBusca.CaractereEscape) ||
                    EF.Functions.Like(cupom.Descricao, padrao, PadraoBusca.CaractereEscape));
            }

            if (query.Situacao is SituacaoCupom situacao)
            {
                cupons = situacao switch
                {
                    SituacaoCupom.Inativo => cupons.Where(c => !c.Ativo),
                    SituacaoCupom.Agendado => cupons.Where(c => c.Ativo && c.InicioUtc > agoraUtc),
                    SituacaoCupom.Expirado => cupons.Where(c => c.Ativo && c.InicioUtc <= agoraUtc && c.FimUtc <= agoraUtc),
                    SituacaoCupom.Esgotado => cupons.Where(c => c.Ativo && c.InicioUtc <= agoraUtc && c.FimUtc > agoraUtc
                        && c.LimiteUtilizacoes != null && c.QuantidadeUtilizada >= c.LimiteUtilizacoes),
                    _ => cupons.Where(c => c.Ativo && c.InicioUtc <= agoraUtc && c.FimUtc > agoraUtc
                        && (c.LimiteUtilizacoes == null || c.QuantidadeUtilizada < c.LimiteUtilizacoes))
                };
            }

            var totalCount = await cupons.CountAsync(cancellationToken);
            var deslocamento = (long)(query.Page - 1) * query.PageSize;

            if (totalCount == 0 || deslocamento >= totalCount)
            {
                return new ResultadoPaginado<CupomDetalhe>(Array.Empty<CupomDetalhe>(), query.Page, query.PageSize, totalCount);
            }

            var crescente = query.Direcao == DirecaoOrdenacao.Asc;

            var ordenados = query.OrdenarPor switch
            {
                OrdenacaoCupom.Codigo => crescente
                    ? cupons.OrderBy(c => c.Codigo)
                    : cupons.OrderByDescending(c => c.Codigo),
                OrdenacaoCupom.Validade => crescente
                    ? cupons.OrderBy(c => c.FimUtc).ThenBy(c => c.Codigo)
                    : cupons.OrderByDescending(c => c.FimUtc).ThenBy(c => c.Codigo),
                OrdenacaoCupom.Utilizacoes => crescente
                    ? cupons.OrderBy(c => c.QuantidadeUtilizada).ThenBy(c => c.Codigo)
                    : cupons.OrderByDescending(c => c.QuantidadeUtilizada).ThenBy(c => c.Codigo),
                _ => crescente
                    ? cupons.OrderBy(c => c.DataCriacao).ThenBy(c => c.Codigo)
                    : cupons.OrderByDescending(c => c.DataCriacao).ThenBy(c => c.Codigo)
            };

            var pagina = await ordenados
                .Skip((int)deslocamento)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

            var totais = await ObterTotaisDescontadosAsync(pagina.Select(cupom => cupom.Id).ToList(), cancellationToken);

            return new ResultadoPaginado<CupomDetalhe>(
                pagina.Select(cupom => Mapear(cupom, totais.GetValueOrDefault(cupom.Id), agoraUtc)).ToList(),
                query.Page,
                query.PageSize,
                totalCount);
        }

        /// <inheritdoc />
        public async Task<CupomDetalhe?> ObterPorIdAsync(Guid id, DateTime agoraUtc, CancellationToken cancellationToken = default)
        {
            var cupom = await _context.Cupons.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (cupom is null)
            {
                return null;
            }

            var totais = await ObterTotaisDescontadosAsync([cupom.Id], cancellationToken);

            return Mapear(cupom, totais.GetValueOrDefault(cupom.Id), agoraUtc);
        }

        /// <inheritdoc />
        public async Task<ResultadoPaginado<UtilizacaoCupomItem>> ListarUtilizacoesAsync(
            Guid cupomId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var utilizacoes = _context.UtilizacoesCupom
                .AsNoTracking()
                .Where(utilizacao => utilizacao.CupomId == cupomId);

            var totalCount = await utilizacoes.CountAsync(cancellationToken);
            var deslocamento = (long)(page - 1) * pageSize;

            if (totalCount == 0 || deslocamento >= totalCount)
            {
                return new ResultadoPaginado<UtilizacaoCupomItem>(Array.Empty<UtilizacaoCupomItem>(), page, pageSize, totalCount);
            }

            var itens = await (
                    from utilizacao in utilizacoes
                        .OrderByDescending(u => u.DataCriacao)
                        .ThenByDescending(u => u.Id)
                        .Skip((int)deslocamento)
                        .Take(pageSize)
                    join cliente in _context.Clientes.AsNoTracking()
                        on utilizacao.ClienteId equals (Guid?)cliente.Id into clientes
                    from cliente in clientes.DefaultIfEmpty()
                    select new UtilizacaoCupomItem(
                        utilizacao.Id,
                        utilizacao.VendaId,
                        utilizacao.ClienteId,
                        cliente != null ? cliente.Nome : null,
                        utilizacao.ValorDesconto,
                        utilizacao.DataCriacao))
                .ToListAsync(cancellationToken);

            return new ResultadoPaginado<UtilizacaoCupomItem>(
                itens.OrderByDescending(item => item.DataCriacao).ToList(),
                page,
                pageSize,
                totalCount);
        }

        /// <summary>
        /// Soma os descontos concedidos por cupom. Os valores ficam em centavos no banco;
        /// a soma é feita na memória porque o SQLite do EF Core não agrega <see cref="decimal"/>.
        /// </summary>
        private async Task<Dictionary<Guid, decimal>> ObterTotaisDescontadosAsync(
            IReadOnlyCollection<Guid> cupomIds,
            CancellationToken cancellationToken)
        {
            if (cupomIds.Count == 0)
            {
                return new Dictionary<Guid, decimal>();
            }

            var valores = await _context.UtilizacoesCupom
                .AsNoTracking()
                .Where(utilizacao => cupomIds.Contains(utilizacao.CupomId))
                .Select(utilizacao => new { utilizacao.CupomId, utilizacao.ValorDesconto })
                .ToListAsync(cancellationToken);

            return valores
                .GroupBy(valor => valor.CupomId)
                .ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(valor => valor.ValorDesconto));
        }

        private static CupomDetalhe Mapear(Cupom cupom, decimal totalDescontado, DateTime agoraUtc) =>
            new(
                cupom.Id,
                cupom.Codigo,
                cupom.Descricao,
                cupom.Tipo,
                cupom.Valor,
                cupom.ValorMinimoCompra,
                cupom.DescontoMaximo,
                cupom.InicioUtc,
                cupom.FimUtc,
                cupom.LimiteUtilizacoes,
                cupom.LimitePorCliente,
                cupom.Ativo,
                cupom.QuantidadeUtilizada,
                totalDescontado,
                cupom.ObterSituacao(agoraUtc),
                cupom.DataCriacao);
    }
}
