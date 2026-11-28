using FornoDigitalApi.Autorizacao;
using FornoDigitalApi.Contracts.Comum;
using FornoDigitalApi.Contracts.Funcionarios;
using FornoDigitalApplication.Autenticacao;
using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Funcionarios.AlterarStatusFuncionario;
using FornoDigitalApplication.Funcionarios.CadastrarFuncionario;
using FornoDigitalApplication.Funcionarios.Comum;
using FornoDigitalApplication.Funcionarios.CriarContaFuncionario;
using FornoDigitalApplication.Funcionarios.DefinirFuncoesFuncionario;
using FornoDigitalApplication.Funcionarios.EditarFuncionario;
using FornoDigitalApplication.Funcionarios.ListarFuncionariosPaginado;
using FornoDigitalApplication.Funcionarios.ObterFuncionario;
using FornoDigitalApplication.Funcionarios.RedefinirSenhaFuncionario;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FornoDigitalApi.Controllers.Funcionarios
{
    /// <summary>
    /// Gerencia os funcionários e as suas contas de acesso.
    /// </summary>
    /// <remarks>
    /// As rotas começam com <c>/api/funcionarios</c>. Consultas: Administrador e Gerente.
    /// Alterações: somente Administrador. Funcionários não são excluídos; são desativados.
    /// </remarks>
    [ApiController]
    [Route("api/funcionarios")]
    public sealed class FuncionariosController : ControllerBase
    {
        // Campos aceitos no parâmetro sortBy da listagem paginada.
        private static readonly IReadOnlyDictionary<string, OrdenacaoFuncionario> OrdenacoesPermitidas =
            new Dictionary<string, OrdenacaoFuncionario>(StringComparer.OrdinalIgnoreCase)
            {
                ["nome"] = OrdenacaoFuncionario.Nome,
                ["cargo"] = OrdenacaoFuncionario.Cargo,
                ["dataCadastro"] = OrdenacaoFuncionario.DataCadastro
            };

        // Valores aceitos no parâmetro status da listagem paginada.
        private static readonly IReadOnlyDictionary<string, FiltroStatusFuncionario> StatusPermitidos =
            new Dictionary<string, FiltroStatusFuncionario>(StringComparer.OrdinalIgnoreCase)
            {
                ["todos"] = FiltroStatusFuncionario.Todos,
                ["ativos"] = FiltroStatusFuncionario.Ativos,
                ["inativos"] = FiltroStatusFuncionario.Inativos
            };

        private readonly ListarFuncionariosPaginadoHandler _listarFuncionariosPaginadoHandler;
        private readonly ObterFuncionarioHandler _obterFuncionarioHandler;
        private readonly CadastrarFuncionarioHandler _cadastrarFuncionarioHandler;
        private readonly EditarFuncionarioHandler _editarFuncionarioHandler;
        private readonly AlterarStatusFuncionarioHandler _alterarStatusFuncionarioHandler;
        private readonly CriarContaFuncionarioHandler _criarContaFuncionarioHandler;
        private readonly DefinirFuncoesFuncionarioHandler _definirFuncoesFuncionarioHandler;
        private readonly RedefinirSenhaFuncionarioHandler _redefinirSenhaFuncionarioHandler;

        /// <summary>
        /// Inicializa o controller com os casos de uso de funcionários.
        /// </summary>
        public FuncionariosController(
            ListarFuncionariosPaginadoHandler listarFuncionariosPaginadoHandler,
            ObterFuncionarioHandler obterFuncionarioHandler,
            CadastrarFuncionarioHandler cadastrarFuncionarioHandler,
            EditarFuncionarioHandler editarFuncionarioHandler,
            AlterarStatusFuncionarioHandler alterarStatusFuncionarioHandler,
            CriarContaFuncionarioHandler criarContaFuncionarioHandler,
            DefinirFuncoesFuncionarioHandler definirFuncoesFuncionarioHandler,
            RedefinirSenhaFuncionarioHandler redefinirSenhaFuncionarioHandler)
        {
            _listarFuncionariosPaginadoHandler = listarFuncionariosPaginadoHandler;
            _obterFuncionarioHandler = obterFuncionarioHandler;
            _cadastrarFuncionarioHandler = cadastrarFuncionarioHandler;
            _editarFuncionarioHandler = editarFuncionarioHandler;
            _alterarStatusFuncionarioHandler = alterarStatusFuncionarioHandler;
            _criarContaFuncionarioHandler = criarContaFuncionarioHandler;
            _definirFuncoesFuncionarioHandler = definirFuncoesFuncionarioHandler;
            _redefinirSenhaFuncionarioHandler = redefinirSenhaFuncionarioHandler;
        }

        /// <summary>
        /// Lista os funcionários de forma paginada.
        /// </summary>
        /// <remarks>
        /// Exemplo: <c>GET /api/funcionarios?page=1&amp;pageSize=50&amp;search=ana&amp;status=ativos</c>
        /// </remarks>
        /// <param name="page">Página desejada, iniciando em 1. Padrão: 1.</param>
        /// <param name="pageSize">Registros por página, entre 1 e 100. Padrão: 50.</param>
        /// <param name="search">Termo pesquisado no nome, cargo, e-mail, login, CPF e telefone.</param>
        /// <param name="status">Situação: <c>todos</c> (padrão), <c>ativos</c> ou <c>inativos</c>.</param>
        /// <param name="sortBy">Campo de ordenação: <c>nome</c> (padrão), <c>cargo</c> ou <c>dataCadastro</c>.</param>
        /// <param name="sortDirection">Direção: <c>asc</c> (padrão) ou <c>desc</c>.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Página de funcionários.</response>
        /// <response code="400">Parâmetros inválidos.</response>
        [HttpGet]
        [Authorize(Policy = PoliticasAcesso.ConsultarFuncionarios)]
        [ProducesResponseType(typeof(ResultadoPaginadoResponse<FuncionarioResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ResultadoPaginadoResponse<FuncionarioResponse>>> ListarFuncionarios(
            [FromQuery] int page = ParametrosPaginacao.PaginaPadrao,
            [FromQuery] int pageSize = ParametrosPaginacao.TamanhoPaginaPadrao,
            [FromQuery] string? search = null,
            [FromQuery] string? status = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortDirection = null,
            CancellationToken cancellationToken = default)
        {
            if (!ConversorParametrosConsulta.TentarConverterOpcao(
                    sortBy, OrdenacoesPermitidas, OrdenacaoFuncionario.Nome, out var ordenarPor))
            {
                ModelState.AddModelError(nameof(sortBy), "Ordenação inválida. Use nome, cargo ou dataCadastro.");
            }

            if (!ConversorParametrosConsulta.TentarConverterOpcao(
                    status, StatusPermitidos, FiltroStatusFuncionario.Todos, out var filtroStatus))
            {
                ModelState.AddModelError(nameof(status), "Situação inválida. Use todos, ativos ou inativos.");
            }

            if (!ConversorParametrosConsulta.TentarConverterDirecao(sortDirection, out var direcao))
            {
                ModelState.AddModelError(nameof(sortDirection), "Direção inválida. Use asc ou desc.");
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                var query = new ListarFuncionariosPaginadoQuery(
                    Page: page,
                    PageSize: pageSize,
                    Busca: search,
                    Status: filtroStatus,
                    OrdenarPor: ordenarPor,
                    Direcao: direcao);

                var resultado = await _listarFuncionariosPaginadoHandler.ListarAsync(query, cancellationToken);

                return Ok(new ResultadoPaginadoResponse<FuncionarioResponse>(
                    Items: resultado.Items.Select(ParaResponse).ToList(),
                    Page: resultado.Page,
                    PageSize: resultado.PageSize,
                    TotalCount: resultado.TotalCount,
                    TotalPages: resultado.TotalPages));
            }
            catch (ArgumentException exception)
            {
                return RespostaValidacao(exception);
            }
        }

        /// <summary>
        /// Consulta um funcionário pelo identificador.
        /// </summary>
        /// <param name="id">Identificador do funcionário.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Dados do funcionário.</response>
        /// <response code="404">Funcionário não encontrado.</response>
        [HttpGet("{id:guid}")]
        [Authorize(Policy = PoliticasAcesso.ConsultarFuncionarios)]
        [ProducesResponseType(typeof(FuncionarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public Task<ActionResult<FuncionarioResponse>> ObterFuncionario(
            [FromRoute] Guid id,
            CancellationToken cancellationToken) =>
            ResponderComFuncionarioAsync(id, StatusCodes.Status200OK, cancellationToken);

        /// <summary>
        /// Cadastra um funcionário e, opcionalmente, a sua conta de acesso.
        /// </summary>
        /// <remarks>
        /// Quando <c>conta</c> é enviada, o funcionário e a conta são gravados juntos.
        /// A senha informada é temporária: a troca é exigida no primeiro acesso.
        /// </remarks>
        /// <response code="201">Funcionário cadastrado.</response>
        /// <response code="400">Dados inválidos, função inexistente, login em uso ou senha fora da política.</response>
        /// <response code="409">CPF já cadastrado.</response>
        [HttpPost("cadastrar")]
        [Authorize(Policy = PoliticasAcesso.GerenciarFuncionarios)]
        [ProducesResponseType(typeof(FuncionarioResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<FuncionarioResponse>> CadastrarFuncionario(
            [FromBody] CadastrarFuncionarioRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var command = new CadastrarFuncionarioCommand(
                    Nome: request.Nome,
                    Cpf: request.Cpf,
                    Telefone: request.Telefone,
                    Email: request.Email,
                    Cargo: request.Cargo,
                    DataContratacao: request.DataContratacao,
                    Conta: request.Conta is null
                        ? null
                        : new DadosContaAcesso(request.Conta.Login, request.Conta.Senha, request.Conta.Funcoes));

                var funcionarioId = await _cadastrarFuncionarioHandler.CadastrarAsync(command, cancellationToken);

                return await ResponderComFuncionarioAsync(
                    funcionarioId,
                    StatusCodes.Status201Created,
                    cancellationToken);
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Edita os dados cadastrais de um funcionário.
        /// </summary>
        /// <param name="id">Identificador do funcionário.</param>
        /// <param name="request">Novos dados; opcionais enviados como null são removidos.</param>
        /// <param name="cancellationToken">Cancelado quando o cliente HTTP abandona a requisição.</param>
        /// <response code="200">Cadastro atualizado.</response>
        /// <response code="400">Dados inválidos.</response>
        /// <response code="404">Funcionário não encontrado.</response>
        /// <response code="409">CPF já cadastrado para outro funcionário.</response>
        [HttpPut("{id:guid}/editar")]
        [Authorize(Policy = PoliticasAcesso.GerenciarFuncionarios)]
        [ProducesResponseType(typeof(FuncionarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<FuncionarioResponse>> EditarFuncionario(
            [FromRoute] Guid id,
            [FromBody] EditarFuncionarioRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                await _editarFuncionarioHandler.EditarAsync(
                    new EditarFuncionarioCommand(
                        Id: id,
                        Nome: request.Nome,
                        Cpf: request.Cpf,
                        Telefone: request.Telefone,
                        Email: request.Email,
                        Cargo: request.Cargo,
                        DataContratacao: request.DataContratacao),
                    cancellationToken);

                return await ResponderComFuncionarioAsync(id, StatusCodes.Status200OK, cancellationToken);
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Ativa ou desativa um funcionário.
        /// </summary>
        /// <remarks>
        /// Ao desativar, as sessões abertas do funcionário são encerradas em até um minuto.
        /// Não é possível desativar a si mesmo nem o último administrador ativo.
        /// </remarks>
        /// <response code="200">Situação alterada.</response>
        /// <response code="404">Funcionário não encontrado.</response>
        /// <response code="409">Desativação não permitida.</response>
        [HttpPatch("{id:guid}/status")]
        [Authorize(Policy = PoliticasAcesso.GerenciarFuncionarios)]
        [ProducesResponseType(typeof(FuncionarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<FuncionarioResponse>> AlterarStatus(
            [FromRoute] Guid id,
            [FromBody] AlterarStatusFuncionarioRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                await _alterarStatusFuncionarioHandler.AlterarAsync(
                    new AlterarStatusFuncionarioCommand(id, request.Ativo!.Value),
                    cancellationToken);

                return await ResponderComFuncionarioAsync(id, StatusCodes.Status200OK, cancellationToken);
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Cria a conta de acesso de um funcionário que ainda não possui conta.
        /// </summary>
        /// <response code="200">Conta criada; retorna o funcionário atualizado.</response>
        /// <response code="400">Login em uso, senha fora da política ou função inexistente.</response>
        /// <response code="404">Funcionário não encontrado.</response>
        /// <response code="409">Funcionário inativo ou que já possui conta.</response>
        [HttpPost("{id:guid}/conta")]
        [Authorize(Policy = PoliticasAcesso.GerenciarFuncionarios)]
        [ProducesResponseType(typeof(FuncionarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<FuncionarioResponse>> CriarConta(
            [FromRoute] Guid id,
            [FromBody] ContaAcessoRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                await _criarContaFuncionarioHandler.CriarAsync(
                    new CriarContaFuncionarioCommand(id, request.Login, request.Senha, request.Funcoes),
                    cancellationToken);

                return await ResponderComFuncionarioAsync(id, StatusCodes.Status200OK, cancellationToken);
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Substitui as funções de acesso de um funcionário.
        /// </summary>
        /// <remarks>
        /// As sessões abertas recebem as novas funções em até um minuto.
        /// Não é possível remover a própria função de Administrador nem a do último administrador ativo.
        /// </remarks>
        /// <response code="200">Funções alteradas; retorna o funcionário atualizado.</response>
        /// <response code="400">Nenhuma função ou função inexistente.</response>
        /// <response code="404">Funcionário não encontrado.</response>
        /// <response code="409">Funcionário sem conta ou alteração não permitida.</response>
        [HttpPut("{id:guid}/funcoes")]
        [Authorize(Policy = PoliticasAcesso.GerenciarFuncionarios)]
        [ProducesResponseType(typeof(FuncionarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<FuncionarioResponse>> DefinirFuncoes(
            [FromRoute] Guid id,
            [FromBody] DefinirFuncoesRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                await _definirFuncoesFuncionarioHandler.DefinirAsync(
                    new DefinirFuncoesFuncionarioCommand(id, request.Funcoes),
                    cancellationToken);

                return await ResponderComFuncionarioAsync(id, StatusCodes.Status200OK, cancellationToken);
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Define uma senha temporária para outro funcionário.
        /// </summary>
        /// <remarks>
        /// A conta é desbloqueada, as sessões abertas são encerradas e a troca de senha
        /// passa a ser exigida no próximo acesso. A própria senha é trocada em <c>POST /api/auth/alterar-senha</c>.
        /// </remarks>
        /// <response code="204">Senha redefinida.</response>
        /// <response code="400">Senha fora da política.</response>
        /// <response code="404">Funcionário não encontrado.</response>
        /// <response code="409">Funcionário sem conta ou tentativa de redefinir a própria senha.</response>
        [HttpPost("{id:guid}/redefinir-senha")]
        [Authorize(Policy = PoliticasAcesso.GerenciarFuncionarios)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RedefinirSenha(
            [FromRoute] Guid id,
            [FromBody] RedefinirSenhaRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                await _redefinirSenhaFuncionarioHandler.RedefinirAsync(
                    new RedefinirSenhaFuncionarioCommand(id, request.NovaSenha),
                    cancellationToken);

                return NoContent();
            }
            catch (Exception exception) when (EhErroDeNegocio(exception))
            {
                return TraduzirErro(exception);
            }
        }

        /// <summary>
        /// Consulta o funcionário atualizado e devolve a resposta com o status informado.
        /// </summary>
        private async Task<ActionResult<FuncionarioResponse>> ResponderComFuncionarioAsync(
            Guid id,
            int statusCode,
            CancellationToken cancellationToken)
        {
            var funcionario = await _obterFuncionarioHandler.ObterAsync(id, cancellationToken);

            if (funcionario is null)
            {
                return NotFound();
            }

            return StatusCode(statusCode, ParaResponse(funcionario));
        }

        /// <summary>
        /// Indica se a exceção representa uma regra de negócio que deve virar uma resposta HTTP.
        /// Outras exceções continuam sendo tratadas como erro interno.
        /// </summary>
        private static bool EhErroDeNegocio(Exception exception) =>
            exception is ArgumentException or InvalidOperationException or KeyNotFoundException;

        /// <summary>
        /// Converte as exceções dos casos de uso em respostas HTTP: 400, 404 ou 409.
        /// </summary>
        private ActionResult TraduzirErro(Exception exception) => exception switch
        {
            KeyNotFoundException => NotFound(new ProblemDetails
            {
                Title = "Funcionário não encontrado.",
                Detail = exception.Message,
                Status = StatusCodes.Status404NotFound
            }),
            InvalidOperationException => Conflict(new ProblemDetails
            {
                Title = "Operação não permitida.",
                Detail = exception.Message,
                Status = StatusCodes.Status409Conflict
            }),
            ArgumentException argumentException => RespostaValidacao(argumentException),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };

        /// <summary>
        /// Devolve um erro de validação (400) com a mensagem da exceção, sem o sufixo técnico do parâmetro.
        /// </summary>
        private ActionResult RespostaValidacao(ArgumentException exception)
        {
            var mensagem = exception.ParamName is null
                ? exception.Message
                : exception.Message.Replace($" (Parameter '{exception.ParamName}')", string.Empty);

            ModelState.AddModelError(exception.ParamName ?? "funcionario", mensagem);

            return ValidationProblem(ModelState);
        }

        /// <summary>
        /// Converte os dados consultados para o contrato da API. Nenhum dado sensível da conta é incluído.
        /// </summary>
        private static FuncionarioResponse ParaResponse(FuncionarioDetalhe funcionario) =>
            new(
                Id: funcionario.Id,
                Nome: funcionario.Nome,
                Cpf: funcionario.Cpf,
                Telefone: funcionario.Telefone,
                Email: funcionario.Email,
                Cargo: funcionario.Cargo,
                DataContratacao: funcionario.DataContratacao,
                Ativo: funcionario.Ativo,
                DataCadastro: funcionario.DataCriacao,
                DataAtualizacao: funcionario.DataAtualizacao,
                Conta: funcionario.Conta is null
                    ? null
                    : new ContaAcessoResponse(
                        Login: funcionario.Conta.Login,
                        Funcoes: funcionario.Conta.Funcoes,
                        Bloqueada: funcionario.Conta.Bloqueada,
                        DeveTrocarSenha: funcionario.Conta.DeveTrocarSenha));
    }
}