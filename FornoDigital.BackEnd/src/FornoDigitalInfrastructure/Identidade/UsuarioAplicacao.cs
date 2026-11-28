using Microsoft.AspNetCore.Identity;

namespace FornoDigitalInfrastructure.Identidade
{
    /// <summary>
    /// Conta de acesso do ASP.NET Core Identity, vinculada a um funcionário.
    /// O Identity guarda nesta tabela o login, o hash da senha (nunca a senha em texto),
    /// o carimbo de segurança e os dados de bloqueio por tentativas inválidas.
    /// </summary>
    public sealed class UsuarioAplicacao : IdentityUser<Guid>
    {
        /// <summary>
        /// Funcionário dono da conta. Cada funcionário possui no máximo uma conta.
        /// </summary>
        public Guid FuncionarioId { get; set; }

        /// <summary>
        /// Indica se a troca de senha é obrigatória no próximo acesso
        /// (conta recém-criada ou senha redefinida por um administrador).
        /// </summary>
        public bool DeveTrocarSenha { get; set; }
    }
}