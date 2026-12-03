using FornoDigitalApi.Autorizacao;
using FornoDigitalApi.Contracts.Entregas;
using FornoDigitalApi.Controllers.Comum;
using FornoDigitalApplication.Entregadores.AlterarStatusEntregador;
using FornoDigitalApplication.Entregadores.CadastrarEntregador;
using FornoDigitalApplication.Entregadores.EditarEntregador;
using FornoDigitalApplication.Entregadores.ListarEntregadores;
using FornoDigitalDomain.Entities.Entregas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FornoDigitalApi.Controllers.Entregas
{
    /// <summary>
    /// Cadastro de entregadores. Entregadores não possuem login no sistema.
    /// </summary>
    /// <remarks>
    /// Listar: quem consulta entregas (para atribuir o entregador). Cadastrar e alterar: Administrador e Gerente.
    /// </remarks>
    [ApiController]
    [Route("api/entregadores")]
    public sealed class EntregadoresController : ControladorNegocioBase
    {
        private readonly ListarEntregadoresHandler _listarHandler;
        private readonly CadastrarEntregadorHandler _cadastrarHandler;
        private readonly EditarEntregadorHandler _editarHandler;
        private readonly AlterarStatusEntregadorHandler _alterarStatusHandler;

        /// <summary>
        /// Inicializa o controller com os casos de uso de entregadores.
        /// </summary>
        public EntregadoresController(
            ListarEntregadoresHandler listarHandler,
            CadastrarEntregadorHandler cadastrarHandler,
            EditarEntregadorHandler editarHandler,
            AlterarStatusEntregadorHandler alterarStatusHandler)
        {
            _listarHandler = listarHandler;
            _cadastrarHandler = cadastrarHandler;
            _editarHandler = editarHandler;
            _alterarStatusHandler = alterarStatusHandler;
        }

        /// <summary>
        /// Lista os entregadores por nome.
        /// </summary>
        /// <param name="somenteAtivos">Quando <c>true</c>, omite os inativos.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Entregadores.</response>
        [HttpGet]
        [Authorize(Policy = PoliticasAcesso.ConsultarEntregas)]
        [ProducesResponseType(typeof(IReadOnlyList<EntregadorResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<EntregadorResponse>>> Listar(
            [FromQuery] bool somenteAtivos = false,
            CancellationToken cancellationToken = default)
        {
            var entregadores = await _listarHandler.ListarAsync(somenteAtivos, cancellationToken);

            return Ok(entregadores.Select(ParaResponse).ToList());
        }

        /// <summary>
        /// Cadastra um entregador.
        /// </summary>
        /// <response code="201">Entregador cadastrado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="409">Nome já cadastrado.</response>
        [HttpPost]
        [Authorize(Policy = PoliticasAcesso.GerenciarEntregadores)]
        [ProducesResponseType(typeof(EntregadorResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<EntregadorResponse>> Cadastrar(
            [FromBody] EntregadorRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var entregador = await _cadastrarHandler.CadastrarAsync(
                    new CadastrarEntregadorCommand(request.Nome, request.Telefone),
                    cancellationToken);

                return StatusCode(StatusCodes.Status201Created, ParaResponse(entregador));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Edita nome e telefone de um entregador.
        /// </summary>
        /// <response code="200">Entregador atualizado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="404">Entregador não encontrado.</response>
        /// <response code="409">Nome já cadastrado.</response>
        [HttpPut("{id:guid}")]
        [Authorize(Policy = PoliticasAcesso.GerenciarEntregadores)]
        [ProducesResponseType(typeof(EntregadorResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<EntregadorResponse>> Editar(
            [FromRoute] Guid id,
            [FromBody] EntregadorRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var entregador = await _editarHandler.EditarAsync(
                    new EditarEntregadorCommand(id, request.Nome, request.Telefone),
                    cancellationToken);

                return Ok(ParaResponse(entregador));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Ativa ou desativa um entregador.
        /// </summary>
        /// <response code="200">Situação alterada.</response>
        /// <response code="404">Entregador não encontrado.</response>
        [HttpPatch("{id:guid}/status")]
        [Authorize(Policy = PoliticasAcesso.GerenciarEntregadores)]
        [ProducesResponseType(typeof(EntregadorResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EntregadorResponse>> AlterarStatus(
            [FromRoute] Guid id,
            [FromBody] AlterarStatusEntregadorRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var entregador = await _alterarStatusHandler.AlterarAsync(
                    new AlterarStatusEntregadorCommand(id, request.Ativo),
                    cancellationToken);

                return Ok(ParaResponse(entregador));
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        private static EntregadorResponse ParaResponse(Entregador entregador) =>
            new(entregador.Id, entregador.Nome, entregador.Telefone, entregador.Ativo, entregador.DataCriacao);
    }
}
