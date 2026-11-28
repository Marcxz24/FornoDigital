using System.Security.Claims;
using FornoDigitalApplication.Autenticacao;

namespace FornoDigitalApi.Autenticacao
{
    /// <summary>
    /// Obtém o funcionário autenticado a partir do cookie de sessão da requisição HTTP atual.
    /// Pode ser registrado como singleton porque lê o contexto a cada acesso.
    /// </summary>
    public sealed class UsuarioAtualHttp : IUsuarioAtual
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Inicializa o serviço com o acesso ao contexto HTTP.
        /// </summary>
        public UsuarioAtualHttp(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <inheritdoc />
        public Guid? FuncionarioId
        {
            get
            {
                var valor = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimsAcesso.FuncionarioId);

                return Guid.TryParse(valor, out var funcionarioId) ? funcionarioId : null;
            }
        }
    }
}