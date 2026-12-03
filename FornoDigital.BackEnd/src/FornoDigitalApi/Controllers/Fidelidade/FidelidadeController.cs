using FornoDigitalApi.Autorizacao;
using FornoDigitalApi.Contracts.Comum;
using FornoDigitalApi.Contracts.Fidelidade;
using FornoDigitalApi.Controllers.Comum;
using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Fidelidade.AjustarPontos;
using FornoDigitalApplication.Fidelidade.ListarClientesFidelidade;
using FornoDigitalApplication.Fidelidade.ObterExtratoFidelidade;
using FornoDigitalDomain.Entities.Fidelidade;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FornoDigitalApi.Controllers.Fidelidade
{
    /// <summary>
    /// Programa de fidelidade: saldo, extrato e ajustes manuais de pontos.
    /// Os pontos de compras e resgates são movimentados automaticamente no registro da venda.
    /// </summary>
    /// <remarks>
    /// Consultar: Administrador, Gerente e Caixa. Ajustar pontos: Administrador e Gerente.
    /// </remarks>
    [ApiController]
    [Route("api/fidelidade")]
    public sealed class FidelidadeController : ControladorNegocioBase
    {
        private static readonly IReadOnlyDictionary<string, OrdenacaoClienteFidelidade> OrdenacoesPermitidas =
            new Dictionary<string, OrdenacaoClienteFidelidade>(StringComparer.OrdinalIgnoreCase)
            {
                ["saldo"] = OrdenacaoClienteFidelidade.Saldo,
                ["nome"] = OrdenacaoClienteFidelidade.Nome
            };

        private readonly ListarClientesFidelidadeHandler _listarHandler;
        private readonly ObterExtratoFidelidadeHandler _extratoHandler;
        private readonly AjustarPontosHandler _ajustarPontosHandler;
        private readonly PoliticaFidelidade _politica;

        /// <summary>
        /// Inicializa o controller com os casos de uso de fidelidade.
        /// </summary>
        public FidelidadeController(
            ListarClientesFidelidadeHandler listarHandler,
            ObterExtratoFidelidadeHandler extratoHandler,
            AjustarPontosHandler ajustarPontosHandler,
            PoliticaFidelidade politica)
        {
            _listarHandler = listarHandler;
            _extratoHandler = extratoHandler;
            _ajustarPontosHandler = ajustarPontosHandler;
            _politica = politica;
        }

        /// <summary>
        /// Regras do programa em vigor.
        /// </summary>
        /// <response code="200">Regras.</response>
        [HttpGet("regras")]
        [Authorize(Policy = PoliticasAcesso.ConsultarFidelidade)]
        [ProducesResponseType(typeof(RegrasFidelidadeResponse), StatusCodes.Status200OK)]
        public ActionResult<RegrasFidelidadeResponse> Regras() =>
            Ok(new RegrasFidelidadeResponse(
                _politica.PontosPorReal,
                _politica.PontosMinimosResgate,
                _politica.ValorPorPonto,
                _politica.PercentualMaximoResgate));

        /// <summary>
        /// Lista os clientes com o saldo de pontos.
        /// </summary>
        /// <param name="page">Página.</param>
        /// <param name="pageSize">Registros por página (1 a 100).</param>
        /// <param name="search">Nome, CPF ou telefone.</param>
        /// <param name="somenteComSaldo">Somente clientes com pontos.</param>
        /// <param name="sortBy"><c>saldo</c> (padrão) ou <c>nome</c>.</param>
        /// <param name="sortDirection"><c>desc</c> (padrão) ou <c>asc</c>.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Página de clientes.</response>
        /// <response code="400">Parâmetros inválidos.</response>
        [HttpGet("clientes")]
        [Authorize(Policy = PoliticasAcesso.ConsultarFidelidade)]
        [ProducesResponseType(typeof(ResultadoPaginadoResponse<ClienteFidelidadeItem>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ResultadoPaginadoResponse<ClienteFidelidadeItem>>> ListarClientes(
            [FromQuery] int page = ParametrosPaginacao.PaginaPadrao,
            [FromQuery] int pageSize = ParametrosPaginacao.TamanhoPaginaPadrao,
            [FromQuery] string? search = null,
            [FromQuery] bool somenteComSaldo = false,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortDirection = null,
            CancellationToken cancellationToken = default)
        {
            if (!ConversorParametrosConsulta.TentarConverterOpcao(sortBy, OrdenacoesPermitidas, OrdenacaoClienteFidelidade.Saldo, out var ordenarPor))
            {
                ModelState.AddModelError(nameof(sortBy), "Ordenação inválida. Use saldo ou nome.");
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
                    new ListarClientesFidelidadeQuery(page, pageSize, search, somenteComSaldo, ordenarPor, direcao),
                    cancellationToken);

                return Ok(new ResultadoPaginadoResponse<ClienteFidelidadeItem>(
                    resultado.Items, resultado.Page, resultado.PageSize, resultado.TotalCount, resultado.TotalPages));
            }
            catch (ArgumentException exception)
            {
                return RespostaValidacao(exception);
            }
        }

        /// <summary>
        /// Saldo e extrato de pontos do cliente, das movimentações mais recentes para as mais antigas.
        /// </summary>
        /// <param name="clienteId">Cliente.</param>
        /// <param name="page">Página.</param>
        /// <param name="pageSize">Registros por página (1 a 100).</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Extrato.</response>
        /// <response code="404">Cliente não encontrado.</response>
        [HttpGet("clientes/{clienteId:guid}/extrato")]
        [Authorize(Policy = PoliticasAcesso.ConsultarFidelidade)]
        [ProducesResponseType(typeof(ExtratoFidelidade), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExtratoFidelidade>> Extrato(
            [FromRoute] Guid clienteId,
            [FromQuery] int page = ParametrosPaginacao.PaginaPadrao,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return Ok(await _extratoHandler.ObterAsync(clienteId, page, pageSize, cancellationToken));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Ajuste manual de pontos (crédito ou débito) com justificativa obrigatória.
        /// </summary>
        /// <param name="clienteId">Cliente.</param>
        /// <param name="request">Pontos e justificativa.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="204">Ajuste registrado.</response>
        /// <response code="400">Pontos ou justificativa inválidos.</response>
        /// <response code="404">Cliente não encontrado.</response>
        /// <response code="409">O débito deixaria o saldo negativo.</response>
        [HttpPost("clientes/{clienteId:guid}/ajustes")]
        [Authorize(Policy = PoliticasAcesso.AjustarPontos)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Ajustar(
            [FromRoute] Guid clienteId,
            [FromBody] AjustarPontosRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                await _ajustarPontosHandler.AjustarAsync(
                    new AjustarPontosCommand(clienteId, request.Pontos, request.Justificativa),
                    cancellationToken);

                return NoContent();
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }
    }
}
