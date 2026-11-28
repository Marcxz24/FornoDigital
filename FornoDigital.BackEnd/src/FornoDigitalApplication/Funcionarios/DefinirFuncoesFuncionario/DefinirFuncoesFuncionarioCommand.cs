namespace FornoDigitalApplication.Funcionarios.DefinirFuncoesFuncionario
{
    /// <summary>
    /// Novas funções de acesso de um funcionário. Substituem todas as funções atuais.
    /// </summary>
    /// <param name="FuncionarioId">Identificador do funcionário.</param>
    /// <param name="Funcoes">Funções que a conta passará a ter.</param>
    public sealed record DefinirFuncoesFuncionarioCommand(
        Guid FuncionarioId,
        IReadOnlyList<string> Funcoes);
}