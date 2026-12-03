using FornoDigitalApi.Autorizacao;
using FornoDigitalApi.Contracts.Comum;
using FornoDigitalApi.Contracts.Cupons;
using FornoDigitalApi.Controllers.Comum;
using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Cupons.AlterarStatusCupom;
using FornoDigitalApplication.Cupons.CadastrarCupom;
using FornoDigitalApplication.Cupons.Comum;
using FornoDigitalApplication.Cupons.EditarCupom;
using FornoDigitalApplication.Cupons.ListarCuponsPaginado;
using FornoDigitalApplication.Cupons.ListarUtilizacoesCupom;
using FornoDigitalDomain.Enums.Cupons;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FornoDigitalApi.Controllers.Cupons
{
    /// <summary>
    /// Cupons de desconto. O uso do cupom na venda é validado pelo registro da venda.
    /// </summary>
    /// <remarks>
    /// Somente Administrador e Gerente. O Caixa apenas digita o código na venda.
    /// </remarks>
    [ApiController]
    [Route("api/cupons")]
    [Authorize(Policy = PoliticasAcesso.GerenciarCupons)]
    public sealed class CuponsController : ControladorNegocioBase
    {
        private static readonly IReadOnlyDictionary<string, OrdenacaoCupom> OrdenacoesPermitidas =
            new Dictionary<string, OrdenacaoCupom>(StringComparer.OrdinalIgnoreCase)
            {
                ["dataCadastro"] = OrdenacaoCupom.DataCadastro,
                ["codigo"] = OrdenacaoCupom.Codigo,
                ["validade"] = OrdenacaoCupom.Validade,
                ["utilizacoes"] = OrdenacaoCupom.Utilizacoes
            };

        private readonly ListarCuponsPaginadoHandler _listarHandler;
        private readonly ListarUtilizacoesCupomHandler _utilizacoesHandler;
        private readonly CadastrarCupomHandler _cadastrarHandler;
        private readonly EditarCupomHandler _editarHandler;
        private readonly AlterarStatusCupomHandler _alterarStatusHandler;

        /// <summary>
        /// Inicializa o controller com os casos de uso de cupons.
        /// </summary>
        public CuponsController(
            ListarCuponsPaginadoHandler listarHandler,
            ListarUtilizacoesCupomHandler utilizacoesHandler,
            CadastrarCupomHandler cadastrarHandler,
            EditarCupomHandler editarHandler,
            AlterarStatusCupomHandler alterarStatusHandler)
        {
            _listarHandler = listarHandler;
            _utilizacoesHandler = utilizacoesHandler;
            _cadastrarHandler = cadastrarHandler;
            _editarHandler = editarHandler;
            _alterarStatusHandler = alterarStatusHandler;
        }

        /// <summary>
        /// Lista os cupons de forma paginada.
        /// </summary>
        /// <param name="page">Página.</param>
        /// <param name="pageSize">Registros por página (1 a 100).</param>
        /// <param name="search">Código ou descrição.</param>
        /// <param name="situacao">1 (Ativo), 2 (Agendado), 3 (Expirado), 4 (Esgotado) ou 5 (Inativo).</param>
        /// <param name="sortBy"><c>dataCadastro</c> (padrão), <c>codigo</c>, <c>validade</c> ou <c>utilizacoes</c>.</param>
        /// <param name="sortDirection"><c>desc</c> (padrão) ou <c>asc</c>.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Página de cupons.</response>
        /// <response code="400">Parâmetros inválidos.</response>
        [HttpGet]
        [ProducesResponseType(typeof(ResultadoPaginadoResponse<CupomDetalhe>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ResultadoPaginadoResponse<CupomDetalhe>>> Listar(
            [FromQuery] int page = ParametrosPaginacao.PaginaPadrao,
            [FromQuery] int pageSize = ParametrosPaginacao.TamanhoPaginaPadrao,
            [FromQuery] string? search = null,
            [FromQuery] SituacaoCupom? situacao = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortDirection = null,
            CancellationToken cancellationToken = default)
        {
            if (!ConversorParametrosConsulta.TentarConverterOpcao(sortBy, OrdenacoesPermitidas, OrdenacaoCupom.DataCadastro, out var ordenarPor))
            {
                ModelState.AddModelError(nameof(sortBy), "Ordenação inválida. Use dataCadastro, codigo, validade ou utilizacoes.");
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
                    new ListarCuponsPaginadoQuery(page, pageSize, search, situacao, ordenarPor, direcao),
                    cancellationToken);

                return Ok(new ResultadoPaginadoResponse<CupomDetalhe>(
                    resultado.Items, resultado.Page, resultado.PageSize, resultado.TotalCount, resultado.TotalPages));
            }
            catch (ArgumentException exception)
            {
                return RespostaValidacao(exception);
            }
        }

        /// <summary>
        /// Histórico de utilização do cupom.
        /// </summary>
        /// <response code="200">Página de utilizações.</response>
        /// <response code="404">Cupom não encontrado.</response>
        [HttpGet("{id:guid}/utilizacoes")]
        [ProducesResponseType(typeof(ResultadoPaginadoResponse<UtilizacaoCupomItem>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ResultadoPaginadoResponse<UtilizacaoCupomItem>>> Utilizacoes(
            [FromRoute] Guid id,
            [FromQuery] int page = ParametrosPaginacao.PaginaPadrao,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var resultado = await _utilizacoesHandler.ListarAsync(id, page, pageSize, cancellationToken);

                return Ok(new ResultadoPaginadoResponse<UtilizacaoCupomItem>(
                    resultado.Items, resultado.Page, resultado.PageSize, resultado.TotalCount, resultado.TotalPages));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Cadastra um cupom.
        /// </summary>
        /// <response code="201">Cupom cadastrado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="409">Código já cadastrado.</response>
        [HttpPost]
        [ProducesResponseType(typeof(CupomDetalhe), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CupomDetalhe>> Cadastrar([FromBody] CupomRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Codigo))
            {
                ModelState.AddModelError(nameof(request.Codigo), "Informe o código do cupom.");
                return ValidationProblem(ModelState);
            }

            try
            {
                var cupom = await _cadastrarHandler.CadastrarAsync(
                    new CadastrarCupomCommand(
                        request.Codigo,
                        request.Descricao,
                        request.Tipo,
                        request.Valor,
                        request.ValorMinimoCompra,
                        request.DescontoMaximo,
                        ParaUtc(request.Inicio),
                        ParaUtc(request.Fim),
                        request.LimiteUtilizacoes,
                        request.LimitePorCliente),
                    cancellationToken);

                return StatusCode(StatusCodes.Status201Created, cupom);
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Edita um cupom. O código não muda; depois do primeiro uso, tipo, valor e desconto máximo ficam bloqueados.
        /// </summary>
        /// <response code="200">Cupom atualizado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="404">Cupom não encontrado.</response>
        /// <response code="409">Alteração bloqueada pelo uso.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(CupomDetalhe), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CupomDetalhe>> Editar(
            [FromRoute] Guid id,
            [FromBody] CupomRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _editarHandler.EditarAsync(
                    new EditarCupomCommand(
                        id,
                        request.Descricao,
                        request.Tipo,
                        request.Valor,
                        request.ValorMinimoCompra,
                        request.DescontoMaximo,
                        ParaUtc(request.Inicio),
                        ParaUtc(request.Fim),
                        request.LimiteUtilizacoes,
                        request.LimitePorCliente),
                    cancellationToken));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Ativa ou desativa um cupom.
        /// </summary>
        /// <response code="200">Situação alterada.</response>
        /// <response code="404">Cupom não encontrado.</response>
        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(CupomDetalhe), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CupomDetalhe>> AlterarStatus(
            [FromRoute] Guid id,
            [FromBody] AlterarStatusCupomRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _alterarStatusHandler.AlterarAsync(new AlterarStatusCupomCommand(id, request.Ativo), cancellationToken));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }
    }
}
