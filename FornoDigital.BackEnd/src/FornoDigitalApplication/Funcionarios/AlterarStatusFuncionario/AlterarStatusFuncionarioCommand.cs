namespace FornoDigitalApplication.Funcionarios.AlterarStatusFuncionario
{
    /// <summary>
    /// Ativa ou desativa um funcionário.
    /// </summary>
    /// <param name="Id">Identificador do funcionário.</param>
    /// <param name="Ativo"><c>true</c> para ativar; <c>false</c> para desativar.</param>
    public sealed record AlterarStatusFuncionarioCommand(Guid Id, bool Ativo);
}