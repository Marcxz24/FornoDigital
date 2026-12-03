using FornoDigitalApplication.Entregas.Comum;

namespace FornoDigitalApplication.Entregas.ObterResumoEntregas
{
    /// <summary>
    /// Período do resumo de entregas. Sem datas, considera todas as entregas.
    /// </summary>
    /// <param name="DataInicioUtc">Início do período (inclusivo, UTC).</param>
    /// <param name="DataFimUtc">Fim do período (exclusivo, UTC).</param>
    public sealed record ObterResumoEntregasQuery(DateTime? DataInicioUtc = null, DateTime? DataFimUtc = null);

    /// <summary>
    /// Quantidade de entregas de um grupo (bairro ou entregador) por status.
    /// </summary>
    /// <param name="Chave">Bairro normalizado ou identificador do entregador (vazio quando sem entregador).</param>
    /// <param name="Nome">Nome exibido do bairro ou do entregador.</param>
    /// <param name="Total">Total de entregas.</param>
    /// <param name="Pendentes">Entregas pendentes.</param>
    /// <param name="EmAndamento">Entregas em andamento.</param>
    /// <param name="Concluidas">Entregas concluídas.</param>
    /// <param name="Canceladas">Entregas canceladas.</param>
    public sealed record ResumoEntregasGrupo(
        string Chave,
        string Nome,
        int Total,
        int Pendentes,
        int EmAndamento,
        int Concluidas,
        int Canceladas);

    /// <summary>
    /// Resumo das entregas agrupadas por bairro e por entregador.
    /// </summary>
    public sealed record ResumoEntregas(
        IReadOnlyList<ResumoEntregasGrupo> PorBairro,
        IReadOnlyList<ResumoEntregasGrupo> PorEntregador);

    /// <summary>
    /// Agrupa as entregas do período por bairro e por entregador.
    /// </summary>
    public sealed class ObterResumoEntregasHandler
    {
        private readonly IEntregaConsultaRepository _consultaRepository;

        /// <summary>
        /// Inicializa o handler com o repositório de leitura de entregas.
        /// </summary>
        public ObterResumoEntregasHandler(IEntregaConsultaRepository consultaRepository)
        {
            _consultaRepository = consultaRepository;
        }

        /// <summary>
        /// Retorna os agrupamentos do período.
        /// </summary>
        /// <exception cref="ArgumentException">Período inválido.</exception>
        public async Task<ResumoEntregas> ObterAsync(
            ObterResumoEntregasQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (query.DataInicioUtc is { } inicio && query.DataFimUtc is { } fim && fim <= inicio)
            {
                throw new ArgumentException("A data final deve ser posterior à data inicial.", nameof(query));
            }

            var porBairro = await _consultaRepository.ResumirPorBairroAsync(query, cancellationToken);
            var porEntregador = await _consultaRepository.ResumirPorEntregadorAsync(query, cancellationToken);

            return new ResumoEntregas(porBairro, porEntregador);
        }
    }
}
