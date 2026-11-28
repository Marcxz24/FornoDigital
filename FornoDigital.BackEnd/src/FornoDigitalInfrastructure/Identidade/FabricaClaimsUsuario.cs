using System.Security.Claims;
using FornoDigitalApplication.Autenticacao;
using FornoDigitalInfrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FornoDigitalInfrastructure.Identidade
{
    /// <summary>
    /// Monta as informações (claims) gravadas no cookie de sessão.
    /// Além do login e das funções adicionados pelo Identity, inclui o identificador
    /// e o nome do funcionário e a obrigação de troca de senha.
    /// </summary>
    public sealed class FabricaClaimsUsuario
        : UserClaimsPrincipalFactory<UsuarioAplicacao, IdentityRole<Guid>>
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa a fábrica com os serviços do Identity e o contexto do banco.
        /// </summary>
        public FabricaClaimsUsuario(
            UserManager<UsuarioAplicacao> userManager,
            RoleManager<IdentityRole<Guid>> roleManager,
            IOptions<IdentityOptions> options,
            FornoDigitalDbContext context)
            : base(userManager, roleManager, options)
        {
            _context = context;
        }

        /// <inheritdoc />
        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(UsuarioAplicacao user)
        {
            var identidade = await base.GenerateClaimsAsync(user);

            identidade.AddClaim(new Claim(ClaimsAcesso.FuncionarioId, user.FuncionarioId.ToString()));
            identidade.AddClaim(new Claim(
                ClaimsAcesso.DeveTrocarSenha,
                user.DeveTrocarSenha ? "true" : "false"));

            var nome = await _context.Funcionarios
                .AsNoTracking()
                .Where(funcionario => funcionario.Id == user.FuncionarioId)
                .Select(funcionario => funcionario.Nome)
                .FirstOrDefaultAsync();

            if (!string.IsNullOrEmpty(nome))
            {
                identidade.AddClaim(new Claim(ClaimsAcesso.Nome, nome));
            }

            return identidade;
        }
    }
}