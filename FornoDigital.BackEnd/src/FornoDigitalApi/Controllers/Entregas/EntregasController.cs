using FornoDigitalApi.Autorizacao;
using FornoDigitalApi.Contracts.Comum;
using FornoDigitalApi.Contracts.Entregas;
using FornoDigitalApi.Controllers.Comum;
using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Entregas.AtribuirEntregador;
using FornoDigitalApplication.Entregas.AtualizarStatusEntrega;
using FornoDigitalApplication.Entregas.Comum;
using FornoDigitalApplication.Entregas.ListarEntregasPaginado;
using FornoDigitalApplication.Entregas.ObterEntregaDaVenda;
using FornoDigitalApplication.Entregas.ObterResumoEntregas;
using FornoDigitalDomain.Enums.Entregas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FornoDigitalApi.Controllers.Entregas
{
    /// <summary>
    /// Consulta e acompanhamento das entregas. As entregas são criadas junto com a venda.
    /// </summary>
    /// <remarks>
    /// Consultar e atualizar: Administrador, Gerente e Caixa. O Estoquista não acessa entregas.
    /// </remarks>
    [ApiController]
    [Route("api/entregas")]
    public sealed class EntregasController : ControladorNegocioBase
    {
        private static readonly IReadOnlyDictionary<string, OrdenacaoEntrega> OrdenacoesPermitidas =
            new Dictionary<string, OrdenacaoEntrega>(StringComparer.OrdinalIgnoreCase)
            {
                ["dataCriacao"] = OrdenacaoEntrega.DataCriacao,
                ["bairro"] = OrdenacaoEntrega.Bairro,
                ["status"] = OrdenacaoEntrega.Status
            };

        private readonly ListarEntregasPaginadoHandler _listarHandler;
        private readonly ObterResumoEntregasHandler _resumoHandler;
        private readonly ObterEntregaDaVendaHandler _obterDaVendaHandler;
        private readonly AtualizarStatusEntregaHandler _atualizarStatusHandler;
        private readonly AtribuirEntregadorHandler _atribuirEntregadorHandler;

        /// <summary>
        /// Inicializa o controller com os casos de uso de entregas.
        /// </summary>
        public EntregasController(
            ListarEntregasPaginadoHandler listarHandler,
            ObterResumoEntregasHandler resumoHandler,
            ObterEntregaDaVendaHandler obterDaVendaHandler,
            AtualizarStatusEntregaHandler atualizarStatusHandler,
            AtribuirEntregadorHandler atribuirEntregadorHandler)
        {
            _listarHandler = listarHandler;
            _resumoHandler = resumoHandler;
            _obterDaVendaHandler = obterDaVendaHandler;
            _atualizarStatusHandler = atualizarStatusHandler;
            _atribuirEntregadorHandler = atribuirEntregadorHandler;
        }

        /// <summary>
        /// Lista as entregas de forma paginada.
        /// </summary>
        /// <param name="page">Página, iniciando em 1.</param>
        /// <param name="pageSize">Registros por página (1 a 100).</param>
        /// <param name="search">Termo pesquisado no nome do cliente, na rua, no bairro e no telefone.</param>
        /// <param name="status">1 (Pendente), 2 (Em andamento), 3 (Concluída) ou 4 (Cancelada).</param>
        /// <param name="bairro">Bairro, sem diferenciar acentos e maiúsculas.</param>
        /// <param name="entregadorId">Entregador.</param>
        /// <param name="semEntregador">Somente entregas sem entregador.</param>
        /// <param name="clienteId">Cliente.</param>
        /// <param name="dataInicio">Início do período (inclusivo).</param>
        /// <param name="dataFim">Fim do período (exclusivo).</param>
        /// <param name="sortBy"><c>dataCriacao</c> (padrão), <c>bairro</c> ou <c>status</c>.</param>
        /// <param name="sortDirection"><c>desc</c> (padrão) ou <c>asc</c>.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Página de entregas.</response>
        /// <response code="400">Parâmetros inválidos.</response>
        [HttpGet]
        [Authorize(Policy = PoliticasAcesso.ConsultarEntregas)]
        [ProducesResponseType(typeof(ResultadoPaginadoResponse<EntregaDetalhe>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ResultadoPaginadoResponse<EntregaDetalhe>>> Listar(
            [FromQuery] int page = ParametrosPaginacao.PaginaPadrao,
            [FromQuery] int pageSize = ParametrosPaginacao.TamanhoPaginaPadrao,
            [FromQuery] string? search = null,
            [FromQuery] StatusEntrega? status = null,
            [FromQuery] string? bairro = null,
            [FromQuery] Guid? entregadorId = null,
            [FromQuery] bool semEntregador = false,
            [FromQuery] Guid? clienteId = null,
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortDirection = null,
            CancellationToken cancellationToken = default)
        {
            if (!ConversorParametrosConsulta.TentarConverterOpcao(sortBy, OrdenacoesPermitidas, OrdenacaoEntrega.DataCriacao, out var ordenarPor))
            {
                ModelState.AddModelError(nameof(sortBy), "Ordenação inválida. Use dataCriacao, bairro ou status.");
            }

            var direcao = DirecaoOrdenacao.Desc;

            if (!string.IsNullOrWhiteSpace(sortDirection)
                && !ConversorParametrosConsulta.TentarConverterDirecao(sortDirection, out direcao))
            {
                ModelState.AddModelError(nameof(sortDirection), "Direção inválida. Use asc ou desc.");
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var resultado = await _listarHandler.ListarAsync(
                    new ListarEntregasPaginadoQuery(
                        page,
                        pageSize,
                        search,
                        status,
                        bairro,
                        entregadorId,
                        semEntregador,
                        clienteId,
                        ParaUtc(dataInicio),
                        ParaUtc(dataFim),
                        ordenarPor,
                        direcao),
                    cancellationToken);

                return Ok(new ResultadoPaginadoResponse<EntregaDetalhe>(
                    resultado.Items, resultado.Page, resultado.PageSize, resultado.TotalCount, resultado.TotalPages));
            }
            catch (ArgumentException exception)
            {
                return RespostaValidacao(exception);
            }
        }

        /// <summary>
        /// Quantidade de entregas por bairro e por entregador, por status.
        /// </summary>
        /// <param name="dataInicio">Início do período (inclusivo).</param>
        /// <param name="dataFim">Fim do período (exclusivo).</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Resumo.</response>
        /// <response code="400">Período inválido.</response>
        [HttpGet("resumo")]
        [Authorize(Policy = PoliticasAcesso.ConsultarEntregas)]
        [ProducesResponseType(typeof(ResumoEntregas), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ResumoEntregas>> Resumo(
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return Ok(await _resumoHandler.ObterAsync(
                    new ObterResumoEntregasQuery(ParaUtc(dataInicio), ParaUtc(dataFim)),
                    cancellationToken));
            }
            catch (ArgumentException exception)
            {
                return RespostaValidacao(exception);
            }
        }

        /// <summary>
        /// Entrega vinculada a uma venda.
        /// </summary>
        /// <param name="vendaId">Venda.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Entrega da venda.</response>
        /// <response code="204">A venda não é para entrega.</response>
        [HttpGet("por-venda/{vendaId:guid}")]
        [Authorize(Policy = PoliticasAcesso.ConsultarEntregas)]
        [ProducesResponseType(typeof(EntregaDetalhe), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<EntregaDetalhe>> ObterPorVenda([FromRoute] Guid vendaId, CancellationToken cancellationToken)
        {
            var entrega = await _obterDaVendaHandler.ObterAsync(vendaId, cancellationToken);

            return entrega is null ? NoContent() : Ok(entrega);
        }

        /// <summary>
        /// Altera o status da entrega: iniciar (2), concluir (3) ou cancelar (4, com motivo).
        /// </summary>
        /// <param name="id">Entrega.</param>
        /// <param name="request">Novo status e motivo.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Entrega atualizada.</response>
        /// <response code="400">Status inválido ou motivo ausente.</response>
        /// <response code="404">Entrega não encontrada.</response>
        /// <response code="409">Transição não permitida.</response>
        [HttpPatch("{id:guid}/status")]
        [Authorize(Policy = PoliticasAcesso.AtualizarEntregas)]
        [ProducesResponseType(typeof(EntregaDetalhe), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<EntregaDetalhe>> AtualizarStatus(
            [FromRoute] Guid id,
            [FromBody] AtualizarStatusEntregaRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _atualizarStatusHandler.AtualizarAsync(
                    new AtualizarStatusEntregaCommand(id, request.Status, request.Motivo),
                    cancellationToken));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Atribui ou troca o entregador de uma entrega pendente ou em andamento.
        /// </summary>
        /// <param name="id">Entrega.</param>
        /// <param name="request">Entregador.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Entrega atualizada.</response>
        /// <response code="404">Entrega ou entregador não encontrado.</response>
        /// <response code="409">Entregador inativo ou entrega finalizada.</response>
        [HttpPatch("{id:guid}/entregador")]
        [Authorize(Policy = PoliticasAcesso.AtualizarEntregas)]
        [ProducesResponseType(typeof(EntregaDetalhe), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<EntregaDetalhe>> AtribuirEntregador(
            [FromRoute] Guid id,
            [FromBody] AtribuirEntregadorRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _atribuirEntregadorHandler.AtribuirAsync(
                    new AtribuirEntregadorCommand(id, request.EntregadorId!.Value),
                    cancellationToken));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }
    }
}
