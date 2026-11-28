using System.Security.Claims;
using System.Threading.RateLimiting;
using FornoDigitalApi.Autenticacao;
using FornoDigitalApi.Autorizacao;
using FornoDigitalApplication.Autenticacao;
using FornoDigitalInfrastructure.Data;
using FornoDigitalInfrastructure.Identidade;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace FornoDigitalApi.Configuracoes
{
    /// <summary>
    /// Registra a autenticação (ASP.NET Core Identity com cookie HttpOnly), as políticas
    /// de autorização e o limite de tentativas de login.
    /// </summary>
    public static class AutenticacaoConfiguracao
    {
        /// <summary>
        /// Nome da política de limite de requisições aplicada ao endpoint de login.
        /// </summary>
        public const string PoliticaLimiteLogin = "login";

        /// <summary>
        /// Nome do cookie de sessão.
        /// </summary>
        public const string NomeCookieSessao = "FornoDigital.Sessao";

        /// <summary>
        /// Adiciona os serviços de autenticação e autorização.
        /// </summary>
        public static IServiceCollection AdicionarAutenticacaoEAutorizacao(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddSingleton<IUsuarioAtual, UsuarioAtualHttp>();

            services
                .AddIdentity<UsuarioAplicacao, IdentityRole<Guid>>(options =>
                {
                    // Política de senha.
                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequiredUniqueChars = 4;

                    // Bloqueio temporário após tentativas inválidas consecutivas.
                    options.Lockout.AllowedForNewUsers = true;
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

                    // O login é o nome de usuário; o e-mail fica apenas no cadastro do funcionário.
                    options.User.RequireUniqueEmail = false;
                    options.SignIn.RequireConfirmedAccount = false;
                })
                .AddEntityFrameworkStores<FornoDigitalDbContext>()
                .AddDefaultTokenProviders()
                .AddErrorDescriber<DescritorErrosIdentidade>()
                .AddClaimsPrincipalFactory<FabricaClaimsUsuario>();

            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.Name = NomeCookieSessao;

                // O JavaScript do navegador não consegue ler o cookie (proteção contra XSS).
                options.Cookie.HttpOnly = true;

                // O cookie só é enviado em requisições do próprio site (proteção contra CSRF).
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

                options.ExpireTimeSpan = TimeSpan.FromHours(10);
                options.SlidingExpiration = true;

                // Uma API responde 401/403 em vez de redirecionar para uma página de login.
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };

                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            });

            // Revalida a sessão a cada minuto: funções alteradas passam a valer e sessões de
            // funcionários desativados ou com senha redefinida são encerradas.
            services.Configure<SecurityStampValidatorOptions>(options =>
            {
                options.ValidationInterval = TimeSpan.FromMinutes(1);
            });

            var autorizacao = services
                .AddAuthorizationBuilder()
                // Endpoints sem política explícita exigem sessão e senha já trocada.
                .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .RequireAssertion(contexto => !DeveTrocarSenha(contexto.User))
                    .Build())
                .AddPolicy(PoliticasAcesso.SessaoAutenticada, politica => politica.RequireAuthenticatedUser());

            foreach (var (nomePolitica, funcoes) in PoliticasAcesso.FuncoesPorPolitica)
            {
                autorizacao.AddPolicy(nomePolitica, politica => politica
                    .RequireAuthenticatedUser()
                    .RequireAssertion(contexto => !DeveTrocarSenha(contexto.User))
                    .RequireRole(funcoes));
            }

            // Limita as tentativas de login por endereço IP, somando-se ao bloqueio por conta.
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy(PoliticaLimiteLogin, contexto =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        contexto.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));
            });

            return services;
        }

        /// <summary>
        /// Indica se a sessão pertence a alguém que ainda precisa trocar a senha temporária.
        /// </summary>
        private static bool DeveTrocarSenha(ClaimsPrincipal usuario) =>
            usuario.HasClaim(ClaimsAcesso.DeveTrocarSenha, "true");
    }
}