namespace FornoDigitalApplication.Autenticacao
{
    /// <summary>
    /// Dados para criar a conta de acesso de um funcionário.
    /// A senha é repassada diretamente ao ASP.NET Core Identity, que grava apenas o hash.
    /// </summary>
    /// <param name="Login">Nome de usuário usado para entrar no sistema.</param>
    /// <param name="Senha">Senha inicial (temporária); a troca é exigida no primeiro acesso.</param>
    /// <param name="Funcoes">Funções de acesso atribuídas à conta.</param>
    public sealed record DadosContaAcesso(
        string Login,
        string Senha,
        IReadOnlyList<string> Funcoes);
}