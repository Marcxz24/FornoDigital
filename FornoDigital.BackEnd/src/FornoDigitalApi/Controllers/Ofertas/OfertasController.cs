using FornoDigitalApi.Autorizacao;
using FornoDigitalApi.Contracts.Comum;
using FornoDigitalApi.Contracts.Ofertas;
using FornoDigitalApi.Controllers.Comum;
using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Ofertas.CadastrarOferta;
using FornoDigitalApplication.Ofertas.CancelarOferta;
using FornoDigitalApplication.Ofertas.Comum;
using FornoDigitalApplication.Ofertas.EditarOferta;
using FornoDigitalApplication.Ofertas.ListarOfertasPaginado;
using FornoDigitalApplication.Ofertas.ListarOfertasVigentes;
using FornoDigitalDomain.Enums.Ofertas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FornoDigitalApi.Controllers.Ofertas
{
    /// <summary>
    /// Ofertas do dia. As ofertas ativas são aplicadas automaticamente nas vendas.
    /// </summary>
    /// <remarks>
    /// Consultar: todas as funções. Cadastrar, editar e cancelar: Administrador e Gerente.
    /// </remarks>
    [ApiController]
    [Route("api/ofertas")]
    public sealed class OfertasController : ControladorNegocioBase
    {
        private static readonly IReadOnlyDictionary<string, OrdenacaoOferta> OrdenacoesPermitidas =
            new Dictionary<string, OrdenacaoOferta>(StringComparer.OrdinalIgnoreCase)
            {
                ["inicio"] = OrdenacaoOferta.Inicio,
                ["titulo"] = OrdenacaoOferta.Titulo,
                ["fim"] = OrdenacaoOferta.Fim
            };

        private readonly ListarOfertasPaginadoHandler _listarHandler;
        private readonly ListarOfertasVigentesHandler _vigentesHandler;
        private readonly CadastrarOfertaHandler _cadastrarHandler;
        private readonly EditarOfertaHandler _editarHandler;
        private readonly CancelarOfertaHandler _cancelarHandler;

        /// <summary>
        /// Inicializa o controller com os casos de uso de ofertas.
        /// </summary>
        public OfertasController(
            ListarOfertasPaginadoHandler listarHandler,
            ListarOfertasVigentesHandler vigentesHandler,
            CadastrarOfertaHandler cadastrarHandler,
            EditarOfertaHandler editarHandler,
            CancelarOfertaHandler cancelarHandler)
        {
            _listarHandler = listarHandler;
            _vigentesHandler = vigentesHandler;
            _cadastrarHandler = cadastrarHandler;
            _editarHandler = editarHandler;
            _cancelarHandler = cancelarHandler;
        }

        /// <summary>
        /// Lista as ofertas de forma paginada.
        /// </summary>
        /// <param name="page">Página.</param>
        /// <param name="pageSize">Registros por página (1 a 100).</param>
        /// <param name="search">Título ou nome do produto.</param>
        /// <param name="situacao">1 (Agendada), 2 (Ativa), 3 (Encerrada), 4 (Cancelada) ou 5 (Esgotada).</param>
        /// <param name="produtoId">Produto.</param>
        /// <param name="sortBy"><c>inicio</c> (padrão), <c>titulo</c> ou <c>fim</c>.</param>
        /// <param name="sortDirection"><c>desc</c> (padrão) ou <c>asc</c>.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Página de ofertas.</response>
        /// <response code="400">Parâmetros inválidos.</response>
        [HttpGet]
        [Authorize(Policy = PoliticasAcesso.ConsultarOfertas)]
        [ProducesResponseType(typeof(ResultadoPaginadoResponse<OfertaDetalhe>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ResultadoPaginadoResponse<OfertaDetalhe>>> Listar(
            [FromQuery] int page = ParametrosPaginacao.PaginaPadrao,
            [FromQuery] int pageSize = ParametrosPaginacao.TamanhoPaginaPadrao,
            [FromQuery] string? search = null,
            [FromQuery] SituacaoOferta? situacao = null,
            [FromQuery] Guid? produtoId = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortDirection = null,
            CancellationToken cancellationToken = default)
        {
            if (!ConversorParametrosConsulta.TentarConverterOpcao(sortBy, OrdenacoesPermitidas, OrdenacaoOferta.Inicio, out var ordenarPor))
            {
                ModelState.AddModelError(nameof(sortBy), "Ordenação inválida. Use inicio, titulo ou fim.");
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
                    new ListarOfertasPaginadoQuery(page, pageSize, search, situacao, produtoId, ordenarPor, direcao),
                    cancellationToken);

                return Ok(new ResultadoPaginadoResponse<OfertaDetalhe>(
                    resultado.Items, resultado.Page, resultado.PageSize, resultado.TotalCount, resultado.TotalPages));
            }
            catch (ArgumentException exception)
            {
                return RespostaValidacao(exception);
            }
        }

        /// <summary>
        /// Ofertas ativas agora (usadas para destacar os produtos no caixa).
        /// </summary>
        /// <response code="200">Ofertas ativas.</response>
        [HttpGet("vigentes")]
        [Authorize(Policy = PoliticasAcesso.ConsultarOfertas)]
        [ProducesResponseType(typeof(IReadOnlyList<OfertaDetalhe>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<OfertaDetalhe>>> Vigentes(CancellationToken cancellationToken) =>
            Ok(await _vigentesHandler.ListarAsync(cancellationToken));

        /// <summary>
        /// Cadastra uma oferta do dia.
        /// </summary>
        /// <response code="201">Oferta cadastrada.</response>
        /// <response code="400">Dados inválidos (preço, período ou limites).</response>
        /// <response code="404">Produto não encontrado.</response>
        /// <response code="409">Conflito com outra oferta do produto ou período já encerrado.</response>
        [HttpPost]
        [Authorize(Policy = PoliticasAcesso.GerenciarOfertas)]
        [ProducesResponseType(typeof(OfertaDetalhe), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<OfertaDetalhe>> Cadastrar(
            [FromBody] OfertaRequest request,
            CancellationToken cancellationToken)
        {
            if (request.ProdutoId is not Guid produtoId || produtoId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(request.ProdutoId), "Selecione o produto da oferta.");
                return ValidationProblem(ModelState);
            }

            try
            {
                var oferta = await _cadastrarHandler.CadastrarAsync(
                    new CadastrarOfertaCommand(
                        request.Titulo,
                        request.Descricao,
                        produtoId,
                        request.PrecoPromocional,
                        ParaUtc(request.Inicio),
                        ParaUtc(request.Fim),
                        request.QuantidadeLimite,
                        request.LimitePorCliente),
                    cancellationToken);

                return StatusCode(StatusCodes.Status201Created, oferta);
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Edita uma oferta. Depois da primeira venda, o preço e o início não podem mudar.
        /// </summary>
        /// <response code="200">Oferta atualizada.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="404">Oferta não encontrada.</response>
        /// <response code="409">Oferta finalizada, alteração bloqueada ou conflito de período.</response>
        [HttpPut("{id:guid}")]
        [Authorize(Policy = PoliticasAcesso.GerenciarOfertas)]
        [ProducesResponseType(typeof(OfertaDetalhe), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<OfertaDetalhe>> Editar(
            [FromRoute] Guid id,
            [FromBody] OfertaRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _editarHandler.EditarAsync(
                    new EditarOfertaCommand(
                        id,
                        request.Titulo,
                        request.Descricao,
                        request.PrecoPromocional,
                        ParaUtc(request.Inicio),
                        ParaUtc(request.Fim),
                        request.QuantidadeLimite,
                        request.LimitePorCliente),
                    cancellationToken));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Cancela uma oferta agendada, ativa ou esgotada.
        /// </summary>
        /// <response code="200">Oferta cancelada.</response>
        /// <response code="404">Oferta não encontrada.</response>
        /// <response code="409">Oferta já cancelada ou encerrada.</response>
        [HttpPatch("{id:guid}/cancelar")]
        [Authorize(Policy = PoliticasAcesso.GerenciarOfertas)]
        [ProducesResponseType(typeof(OfertaDetalhe), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<OfertaDetalhe>> Cancelar([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _cancelarHandler.CancelarAsync(id, cancellationToken));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }
    }
}
