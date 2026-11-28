namespace FornoDigitalApplication.Funcionarios.Comum
{
    /// <summary>
    /// Situação da conta de acesso de um funcionário. Não contém senha nem hash.
    /// </summary>
    /// <param name="Login">Nome de usuário da conta.</param>
    /// <param name="Funcoes">Funções de acesso atribuídas.</param>
    /// <param name="Bloqueada">Indica se a conta está bloqueada temporariamente por tentativas inválidas.</param>
    /// <param name="DeveTrocarSenha">Indica se a troca de senha será exigida no próximo acesso.</param>
    public sealed record ContaAcessoDetalhe(
        string Login,
        IReadOnlyList<string> Funcoes,
        bool Bloqueada,
        bool DeveTrocarSenha);

    /// <summary>
    /// Dados de um funcionário projetados para listagem e consulta.
    /// </summary>
    public sealed record FuncionarioDetalhe(
        Guid Id,
        string Nome,
        string? Cpf,
        string? Telefone,
        string? Email,
        string? Cargo,
        DateOnly? DataContratacao,
        bool Ativo,
        DateTime DataCriacao,
        DateTime? DataAtualizacao,
        ContaAcessoDetalhe? Conta);
}