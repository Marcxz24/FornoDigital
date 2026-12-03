using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Entregas.Comum;
using FornoDigitalDomain.Common;

namespace FornoDigitalApplication.Entregas.ListarEntregasPaginado
{
    /// <summary>
    /// Executa a consulta paginada de entregas.
    /// </summary>
    public sealed class ListarEntregasPaginadoHandler
    {
        private readonly IEntregaConsultaRepository _consultaRepository;

        /// <summary>
        /// Inicializa o handler com o repositório de leitura de entregas.
        /// </summary>
        public ListarEntregasPaginadoHandler(IEntregaConsultaRepository consultaRepository)
        {
            _consultaRepository = consultaRepository;
        }

        /// <summary>
        /// Valida os filtros e retorna a página solicitada.
        /// </summary>
        /// <exception cref="ArgumentException">Paginação, ordenação, status ou período inválidos.</exception>
        public Task<ResultadoPaginado<EntregaDetalhe>> ListarAsync(
            ListarEntregasPaginadoQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            ParametrosPaginacao.Validar(query.Page, query.PageSize);

            if (!Enum.IsDefined(query.OrdenarPor) || !Enum.IsDefined(query.Direcao))
            {
                throw new ArgumentException("A ordenação informada não é válida.", nameof(query));
            }

            if (query.Status is { } status && !Enum.IsDefined(status))
            {
                throw new ArgumentException("O status informado não é válido.", nameof(query));
            }

            if (query.DataInicioUtc is { } inicio && query.DataFimUtc is { } fim && fim <= inicio)
            {
                throw new ArgumentException("A data final deve ser posterior à data inicial.", nameof(query));
            }

            var bairro = ParametrosPaginacao.NormalizarBusca(query.Bairro);

            var consultaNormalizada = query with
            {
                Busca = ParametrosPaginacao.NormalizarBusca(query.Busca),
                // O filtro usa a mesma normalização gravada na entrega (sem acentos e em maiúsculas).
                Bairro = bairro is null ? null : NormalizadorTexto.NormalizarChave(bairro)
            };

            return _consultaRepository.ListarPaginadoAsync(consultaNormalizada, cancellationToken);
        }
    }
}
