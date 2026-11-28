using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Funcionarios
{
    /// <summary>
    /// Dados da conta de acesso criada para um funcionário.
    /// </summary>
    public sealed class ContaAcessoRequest
    {
        /// <summary>
        /// Login (nome de usuário): letras sem acento, números e os caracteres - . _ @ +
        /// </summary>
        [Required(ErrorMessage = "Informe o login.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "O login deve ter entre 3 e 50 caracteres.")]
        [RegularExpression(
            @"^[a-zA-Z0-9._@+-]+$",
            ErrorMessage = "O login deve conter apenas letras sem acento, números e os caracteres - . _ @ +")]
        public string Login { get; init; } = string.Empty;

        /// <summary>
        /// Senha temporária: ao menos 8 caracteres, com letra maiúscula, letra minúscula e número.
        /// A troca é exigida no primeiro acesso.
        /// </summary>
        [Required(ErrorMessage = "Informe a senha temporária.")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "A senha deve ter entre 8 e 128 caracteres.")]
        public string Senha { get; init; } = string.Empty;

        /// <summary>
        /// Funções de acesso: Administrador, Gerente, Caixa e/ou Estoquista.
        /// </summary>
        [Required(ErrorMessage = "Informe ao menos uma função.")]
        [MinLength(1, ErrorMessage = "Informe ao menos uma função.")]
        public List<string> Funcoes { get; init; } = [];
    }
}