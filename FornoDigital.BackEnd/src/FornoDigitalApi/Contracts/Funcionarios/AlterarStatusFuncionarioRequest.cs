using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Funcionarios
{
    /// <summary>
    /// Nova situação de um funcionário.
    /// </summary>
    public sealed class AlterarStatusFuncionarioRequest
    {
        /// <summary>
        /// <c>true</c> para ativar; <c>false</c> para desativar e encerrar as sessões abertas.
        /// </summary>
        [Required(ErrorMessage = "Informe se o funcionário ficará ativo.")]
        public bool? Ativo { get; init; }
    }
}