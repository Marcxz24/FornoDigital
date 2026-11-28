using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Autenticacao
{
    /// <summary>
    /// Credenciais enviadas para entrar no sistema.
    /// </summary>
    public sealed class LoginRequest
    {
        /// <summary>
        /// Login (nome de usuário) do funcionário.
        /// </summary>
        [Required(ErrorMessage = "Informe o login.")]
        [StringLength(50, ErrorMessage = "O login deve ter no máximo 50 caracteres.")]
        public string Login { get; init; } = string.Empty;

        /// <summary>
        /// Senha da conta.
        /// </summary>
        [Required(ErrorMessage = "Informe a senha.")]
        [StringLength(128, ErrorMessage = "A senha deve ter no máximo 128 caracteres.")]
        public string Senha { get; init; } = string.Empty;
    }
}