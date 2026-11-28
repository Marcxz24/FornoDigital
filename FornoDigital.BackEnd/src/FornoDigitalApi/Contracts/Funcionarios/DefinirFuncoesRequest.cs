using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Funcionarios
{
    /// <summary>
    /// Funções que a conta de acesso passará a ter, substituindo as atuais.
    /// </summary>
    public sealed class DefinirFuncoesRequest
    {
        /// <summary>
        /// Funções de acesso: Administrador, Gerente, Caixa e/ou Estoquista.
        /// </summary>
        [Required(ErrorMessage = "Informe ao menos uma função.")]
        [MinLength(1, ErrorMessage = "Informe ao menos uma função.")]
        public List<string> Funcoes { get; init; } = [];
    }
}