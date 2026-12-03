using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Entregas.ListarEntregasPaginado;
using FornoDigitalApplication.Entregas.ObterResumoEntregas;

namespace FornoDigitalApplication.Entregas.Comum
{
    /// <summary>
    /// Contrato de leitura das entregas. Filtros, agrupamentos e paginação são feitos no banco.
    /// </summary>
    public interface IEntregaConsultaRepository
    {
        /// <summary>Retorna uma página de entregas conforme os filtros já validados.</summary>
        Task<ResultadoPaginado<EntregaDetalhe>> ListarPaginadoAsync(
            ListarEntregasPaginadoQuery query,
            CancellationToken cancellationToken = default);

        /// <summary>Retorna a entrega da venda, quando houver.</summary>
        Task<EntregaDetalhe?> ObterPorVendaAsync(Guid vendaId, CancellationToken cancellationToken = default);

        /// <summary>Retorna a entrega pelo identificador.</summary>
        Task<EntregaDetalhe?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>Conta as entregas do período por bairro (agrupado pelo nome normalizado).</summary>
        Task<IReadOnlyList<ResumoEntregasGrupo>> ResumirPorBairroAsync(
            ObterResumoEntregasQuery query,
            CancellationToken cancellationToken = default);

        /// <summary>Conta as entregas do período por entregador.</summary>
        Task<IReadOnlyList<ResumoEntregasGrupo>> ResumirPorEntregadorAsync(
            ObterResumoEntregasQuery query,
            CancellationToken cancellationToken = default);
    }
}
