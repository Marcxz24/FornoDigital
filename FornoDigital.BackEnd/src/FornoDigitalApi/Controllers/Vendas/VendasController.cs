using FornoDigitalApi.Autorizacao;
using FornoDigitalApi.Contracts.Vendas;
using FornoDigitalApplication.Vendas.CalcularVenda;
using FornoDigitalApplication.Vendas.ListarVendas;
using FornoDigitalApplication.Vendas.ObterVenda;
using FornoDigitalApplication.Vendas.Precificacao;
using FornoDigitalApplication.Vendas.RegistrarVenda;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FornoDigitalApi.Controllers.Vendas
{
    /// <summary>
    /// Gerencia as rotas relacionadas às vendas.
    /// </summary>
    [ApiController]
    [Route("api/vendas")]
    [Authorize(Policy = PoliticasAcesso.OperarVendas)]
    public sealed class VendasController : ControllerBase
    {
        private readonly RegistrarVendaHandler _registrarVendaHandler;

        private readonly CalcularVendaHandler _calcularVendaHandler;

        private readonly ObterVendaHandler _obterVendaHandler;

        private readonly ListarVendasHandler _listarVendasHandler;

        /// <summary>
        /// Inicializa o controller com os casos de uso de vendas.
        /// </summary>
        public VendasController(
            RegistrarVendaHandler registrarVendaHandler,
            CalcularVendaHandler calcularVendaHandler,
            ObterVendaHandler obterVendaHandler,
            ListarVendasHandler listarVendasHandler)
        {
            _registrarVendaHandler = registrarVendaHandler;
            _calcularVendaHandler = calcularVendaHandler;
            _obterVendaHandler = obterVendaHandler;
            _listarVendasHandler = listarVendasHandler;
        }

        /// <summary>
        /// Calcula a prévia da venda: ofertas do dia, cupom, desconto manual, pontos e total.
        /// Nada é gravado.
        /// </summary>
        /// <remarks>
        /// É a fonte dos valores exibidos no caixa; o registro usa o mesmo cálculo.
        /// Cupom ou resgate inválidos não geram erro: voltam em <c>mensagemCupom</c> e <c>mensagemPontos</c>.
        /// </remarks>
        /// <response code="200">Valores calculados.</response>
        /// <response code="400">Itens ou desconto manual inválidos.</response>
        /// <response code="404">Cliente ou produto não encontrado.</response>
        /// <response code="409">Produto indisponível.</response>
        [HttpPost("calcular")]
        [ProducesResponseType(typeof(PrecificacaoVenda), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<PrecificacaoVenda>> Calcular(
            [FromBody] CalcularVendaRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var resultado = await _calcularVendaHandler.CalcularAsync(
                    new EntradaPrecificacaoVenda(
                        request.ClienteId,
                        request.Itens.Select(item => new ItemPedidoVenda(item.ProdutoId, item.Quantidade)).ToList(),
                        request.CodigoCupom,
                        request.Desconto,
                        request.PontosResgatar),
                    cancellationToken);

                return Ok(resultado);
            }
            catch (Exception exception) when (exception is ArgumentException or KeyNotFoundException or InvalidOperationException)
            {
                return TraduzirErro(exception, "Não foi possível calcular a venda.");
            }
        }

        /// <summary>
        /// Registra uma venda com seus itens e valores calculados.
        /// </summary>
        /// <remarks>
        /// O cliente é opcional. Preços, ofertas, cupom e pontos são recalculados pelo backend;
        /// o estoque, a quantidade das ofertas, o uso do cupom, os pontos e a entrega são gravados
        /// na mesma transação. Repetir a requisição com a mesma <c>chaveIdempotencia</c> devolve
        /// a venda já registrada (200) em vez de criar outra.
        /// </remarks>
        /// <param name="request">Cliente opcional, itens, descontos, entrega e chave de idempotência.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="201">Venda registrada.</response>
        /// <response code="200">Venda já registrada anteriormente com a mesma chave.</response>
        /// <response code="400">Dados inválidos ou desconto fora das regras.</response>
        /// <response code="404">Cliente, produto ou entregador não encontrado.</response>
        /// <response code="409">Produto indisponível, estoque insuficiente, cupom inválido, oferta esgotada ou pontos insuficientes.</response>
        [HttpPost("registrar")]
        [ProducesResponseType(typeof(VendaResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(VendaResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<VendaResponse>> Registrar(
            [FromBody] RegistrarVendaRequest request,
            CancellationToken cancellationToken)
        {
            var command = new RegistrarVendaCommand(
                ClienteId: request.ClienteId,
                Itens: request.Itens
                    .Select(item => new RegistrarVendaItemCommand(
                        item.ProdutoId,
                        item.Quantidade))
                    .ToList(),
                FormaPagamento: request.FormaPagamento,
                Desconto: request.Desconto,
                CodigoCupom: request.CodigoCupom,
                PontosResgatar: request.PontosResgatar,
                Entrega: request.Entrega is null
                    ? null
                    : new DadosEntregaCommand(
                        request.Entrega.Cep,
                        request.Entrega.Rua,
                        request.Entrega.Numero,
                        request.Entrega.Complemento,
                        request.Entrega.Bairro,
                        request.Entrega.Cidade,
                        request.Entrega.Referencia,
                        request.Entrega.TelefoneContato,
                        request.Entrega.Observacoes,
                        request.Entrega.EntregadorId),
                ChaveIdempotencia: request.ChaveIdempotencia);

            try
            {
                var resultado = await _registrarVendaHandler.RegistrarAsync(command, cancellationToken);
                var response = VendaResponse.DeVenda(resultado.Venda);

                return resultado.JaRegistrada
                    ? Ok(response)
                    : StatusCode(StatusCodes.Status201Created, response);
            }
            catch (Exception exception) when (exception is ArgumentException or KeyNotFoundException or InvalidOperationException)
            {
                return TraduzirErro(exception, "Não foi possível registrar a venda.");
            }
        }

        /// <summary>
        /// Consulta uma venda pelo identificador, incluindo os itens associados.
        /// </summary>
        /// <param name="id">Identificador da venda.</param>
        /// <response code="200">Venda encontrada.</response>
        /// <response code="404">Venda não encontrada.</response>
        [HttpGet("obter-venda/{id:guid}")]
        [ProducesResponseType(typeof(VendaResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VendaResponse>> ObterVenda([FromRoute] Guid id)
        {
            var venda = await _obterVendaHandler.HandleAsync(
                new ObterVendaQuery(id));

            if (venda is null)
            {
                return NotFound();
            }

            return Ok(VendaResponse.DeVenda(venda));
        }

        /// <summary>
        /// Lista todas as vendas cadastradas, incluindo os itens de cada venda.
        /// </summary>
        /// <response code="200">Lista de vendas, que pode estar vazia.</response>
        [HttpGet("listar-vendas")]
        [ProducesResponseType(typeof(IReadOnlyList<VendaResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<VendaResponse>>> ListarVendas(
            CancellationToken cancellationToken)
        {
            var vendas = await _listarVendasHandler.HandleAsync(
                new ListarVendasQuery(),
                cancellationToken);

            return Ok(vendas.Select(VendaResponse.DeVenda).ToList());
        }

        /// <summary>
        /// Converte as exceções em 400, 404 ou 409, mantendo as mensagens dos casos de uso.
        /// </summary>
        private ActionResult TraduzirErro(Exception exception, string titulo)
        {
            var mensagem = exception is ArgumentException argumentException && argumentException.ParamName is not null
                ? exception.Message.Replace($" (Parameter '{argumentException.ParamName}')", string.Empty)
                : exception.Message;

            var status = exception switch
            {
                KeyNotFoundException => StatusCodes.Status404NotFound,
                InvalidOperationException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            };

            return StatusCode(status, new ProblemDetails
            {
                Title = titulo,
                Detail = mensagem,
                Status = status
            });
        }
    }
}
