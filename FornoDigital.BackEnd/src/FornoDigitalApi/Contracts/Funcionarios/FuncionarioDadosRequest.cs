using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Funcionarios
{
    /// <summary>
    /// Dados cadastrais de um funcionário, comuns ao cadastro e à edição.
    /// </summary>
    public class FuncionarioDadosRequest
    {
        /// <summary>
        /// Nome completo. Obrigatório.
        /// </summary>
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
        public string Nome { get; init; } = string.Empty;

        /// <summary>
        /// CPF com 11 dígitos, sem pontuação. Opcional.
        /// </summary>
        [RegularExpression(@"^\d{11}$", ErrorMessage = "O CPF deve conter 11 dígitos.")]
        public string? Cpf { get; init; }

        /// <summary>
        /// Telefone de contato. Opcional.
        /// </summary>
        [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres.")]
        public string? Telefone { get; init; }

        /// <summary>
        /// E-mail de contato. Opcional.
        /// </summary>
        [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
        [StringLength(254)]
        public string? Email { get; init; }

        /// <summary>
        /// Cargo descritivo. Não define permissões. Opcional.
        /// </summary>
        [StringLength(80, ErrorMessage = "O cargo deve ter no máximo 80 caracteres.")]
        public string? Cargo { get; init; }

        /// <summary>
        /// Data de contratação (yyyy-MM-dd). Opcional.
        /// </summary>
        public DateOnly? DataContratacao { get; init; }
    }
}