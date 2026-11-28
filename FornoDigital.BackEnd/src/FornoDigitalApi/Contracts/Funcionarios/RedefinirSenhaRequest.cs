using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Funcionarios
{
    /// <summary>
    /// Senha temporária definida por um administrador para outro funcionário.
    /// </summary>
    public sealed class RedefinirSenhaRequest
    {
        /// <summary>
        /// Senha temporária: ao menos 8 caracteres, com letra maiúscula, letra minúscula e número.
        /// A troca é exigida no próximo acesso.
        /// </summary>
        [Required(ErrorMessage = "Informe a senha temporária.")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "A senha deve ter entre 8 e 128 caracteres.")]
        public string NovaSenha { get; init; } = string.Empty;
    }
}