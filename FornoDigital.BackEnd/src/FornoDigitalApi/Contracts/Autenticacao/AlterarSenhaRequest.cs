using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Autenticacao
{
    /// <summary>
    /// Dados para a pessoa autenticada trocar a própria senha.
    /// </summary>
    public sealed class AlterarSenhaRequest
    {
        /// <summary>
        /// Senha atual (ou a senha temporária recebida).
        /// </summary>
        [Required(ErrorMessage = "Informe a senha atual.")]
        [StringLength(128)]
        public string SenhaAtual { get; init; } = string.Empty;

        /// <summary>
        /// Nova senha: ao menos 8 caracteres, com letra maiúscula, letra minúscula e número.
        /// </summary>
        [Required(ErrorMessage = "Informe a nova senha.")]
        [StringLength(128, MinimumLength = 8, ErrorMessage = "A nova senha deve ter entre 8 e 128 caracteres.")]
        public string NovaSenha { get; init; } = string.Empty;
    }
}