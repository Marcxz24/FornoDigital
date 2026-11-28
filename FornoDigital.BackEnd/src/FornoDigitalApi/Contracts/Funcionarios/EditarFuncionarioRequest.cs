namespace FornoDigitalApi.Contracts.Funcionarios
{
    /// <summary>
    /// Novos dados cadastrais de um funcionário. Dados opcionais enviados como <c>null</c> são removidos.
    /// A conta de acesso é alterada pelos endpoints próprios.
    /// </summary>
    public sealed class EditarFuncionarioRequest : FuncionarioDadosRequest
    {
    }
}