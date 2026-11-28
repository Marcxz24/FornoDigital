namespace FornoDigitalApplication.Funcionarios.RedefinirSenhaFuncionario
{
    /// <summary>
    /// Nova senha temporária de um funcionário, definida por um administrador.
    /// </summary>
    /// <param name="FuncionarioId">Identificador do funcionário.</param>
    /// <param name="NovaSenha">Senha temporária; a troca é exigida no próximo acesso.</param>
    public sealed record RedefinirSenhaFuncionarioCommand(Guid FuncionarioId, string NovaSenha);
}