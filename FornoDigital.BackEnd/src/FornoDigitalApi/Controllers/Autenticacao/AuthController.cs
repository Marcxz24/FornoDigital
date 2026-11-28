using System.Security.Claims;
using FornoDigitalApi.Autorizacao;
using FornoDigitalApi.Configuracoes;
using FornoDigitalApi.Contracts.Autenticacao;
using FornoDigitalApplication.Autenticacao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FornoDigitalApi.Controllers.Autenticacao
{
    /// <summary>
    /// Gerencia a sessão: login, logout, dados da sessão atual e troca da própria senha.
    /// </summary>
    /// <remarks>
    /// A sessão é mantida em um cookie HttpOnly emitido pela API; o frontend não guarda tokens.
    /// No Swagger, chame <c>POST /api/auth/login</c> e as demais rotas passam a usar o cookie.
    /// </remarks>
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController : ControllerBase
    {
        private readonly IServicoIdentidade _servicoIdentidade;

        /// <summary>
        /// Inicializa o controller com o serviço de identidade.
        /// </summary>
        public AuthController(IServicoIdentidade servicoIdentidade)
        {
            _servicoIdentidade = servicoIdentidade;
        }

        /// <summary>
        /// Entra no sistema e emite o cookie de sessão.
        /// </summary>
        /// <remarks>
        /// Após 5 tentativas inválidas consecutivas a conta fica bloqueada por 15 minutos.
        /// A mensagem de falha é a mesma para usuário inexistente, senha incorreta e conta bloqueada,
        /// para não revelar quais logins existem.
        /// </remarks>
        /// <response code="200">Sessão criada.</response>
        /// <response code="400">Login ou senha não informados.</response>
        /// <response code="401">Credenciais inválidas ou conta bloqueada temporariamente.</response>
        /// <response code="403">Funcionário desativado.</response>
        /// <response code="429">Muitas tentativas em pouco tempo.</response>
        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting(AutenticacaoConfiguracao.PoliticaLimiteLogin)]
        [ProducesResponseType(typeof(SessaoUsuarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<ActionResult<SessaoUsuarioResponse>> Login(
            [FromBody] LoginRequest request,
            CancellationToken cancellationToken)
        {
            var resultado = await _servicoIdentidade.EntrarAsync(request.Login, request.Senha, cancellationToken);

            if (resultado.Status == StatusLogin.Sucesso && resultado.Sessao is not null)
            {
                return Ok(ParaResponse(resultado.Sessao));
            }

            if (resultado.Status == StatusLogin.Inativo)
            {
                return Problem(
                    statusCode: StatusCodes.Status403Forbidden,
                    title: "Acesso desativado",
                    detail: "Seu acesso está desativado. Procure um administrador.");
            }

            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Falha na autenticação",
                detail: "Usuário ou senha inválidos. Após várias tentativas, o acesso fica bloqueado por alguns minutos.");
        }

        /// <summary>
        /// Encerra a sessão e remove o cookie.
        /// </summary>
        /// <response code="204">Sessão encerrada.</response>
        [HttpPost("logout")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout()
        {
            await _servicoIdentidade.SairAsync();

            return NoContent();
        }

        /// <summary>
        /// Retorna os dados da sessão atual, usados para restaurar a sessão ao recarregar a página.
        /// </summary>
        /// <response code="200">Dados da sessão.</response>
        /// <response code="401">Não há sessão válida.</response>
        [HttpGet("me")]
        [Authorize(Policy = PoliticasAcesso.SessaoAutenticada)]
        [ProducesResponseType(typeof(SessaoUsuarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<SessaoUsuarioResponse> ObterSessao()
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimsAcesso.FuncionarioId), out var funcionarioId))
            {
                return Unauthorized();
            }

            var sessao = new SessaoUsuario(
                FuncionarioId: funcionarioId,
                Nome: User.FindFirstValue(ClaimsAcesso.Nome) ?? string.Empty,
                Login: User.Identity?.Name ?? string.Empty,
                Funcoes: FuncoesAcesso.Todas.Where(User.IsInRole).ToList(),
                DeveTrocarSenha: User.HasClaim(ClaimsAcesso.DeveTrocarSenha, "true"));

            return Ok(ParaResponse(sessao));
        }

        /// <summary>
        /// Troca a senha da pessoa autenticada, conferindo a senha atual.
        /// </summary>
        /// <remarks>
        /// Também é usado no primeiro acesso, quando a troca da senha temporária é obrigatória.
        /// O cookie é renovado; consulte <c>GET /api/auth/me</c> para obter as permissões atualizadas.
        /// </remarks>
        /// <response code="204">Senha alterada.</response>
        /// <response code="400">Senha atual incorreta ou nova senha fora da política.</response>
        /// <response code="401">Não há sessão válida.</response>
        [HttpPost("alterar-senha")]
        [Authorize(Policy = PoliticasAcesso.SessaoAutenticada)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaRequest request)
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimsAcesso.FuncionarioId), out var funcionarioId))
            {
                return Unauthorized();
            }

            var resultado = await _servicoIdentidade.AlterarSenhaAsync(
                funcionarioId,
                request.SenhaAtual,
                request.NovaSenha);

            if (!resultado.Sucesso)
            {
                foreach (var erro in resultado.Erros)
                {
                    ModelState.AddModelError("senha", erro);
                }

                return ValidationProblem(ModelState);
            }

            return NoContent();
        }

        /// <summary>
        /// Converte a sessão para o contrato da API, incluindo as permissões calculadas.
        /// </summary>
        private static SessaoUsuarioResponse ParaResponse(SessaoUsuario sessao) =>
            new(
                FuncionarioId: sessao.FuncionarioId,
                Nome: sessao.Nome,
                Login: sessao.Login,
                Funcoes: sessao.Funcoes,
                Permissoes: PoliticasAcesso.ObterPermissoes(sessao.Funcoes, sessao.DeveTrocarSenha),
                DeveTrocarSenha: sessao.DeveTrocarSenha);
    }
}