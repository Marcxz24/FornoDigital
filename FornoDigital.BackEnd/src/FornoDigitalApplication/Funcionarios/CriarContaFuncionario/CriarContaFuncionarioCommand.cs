namespace FornoDigitalApplication.Funcionarios.CriarContaFuncionario
{
    /// <summary>
    /// Dados para criar a conta de acesso de um funcionário já cadastrado.
    /// </summary>
    /// <param name="FuncionarioId">Identificador do funcionário.</param>
    /// <param name="Login">Nome de usuário usado para entrar no sistema.</param>
    /// <param name="Senha">Senha temporária; a troca é exigida no primeiro acesso.</param>
    /// <param name="Funcoes">Funções de acesso atribuídas.</param>
    public sealed record CriarContaFuncionarioCommand(
        Guid FuncionarioId,
        string Login,
        string Senha,
        IReadOnlyList<string> Funcoes);
}