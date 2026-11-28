namespace FornoDigitalApi.Contracts.Funcionarios
{
    /// <summary>
    /// Situação da conta de acesso de um funcionário. Não contém senha nem hash.
    /// </summary>
    /// <param name="Login">Login da conta.</param>
    /// <param name="Funcoes">Funções de acesso atribuídas.</param>
    /// <param name="Bloqueada">Indica bloqueio temporário por tentativas de login inválidas.</param>
    /// <param name="DeveTrocarSenha">Indica se a troca de senha será exigida no próximo acesso.</param>
    public sealed record ContaAcessoResponse(
        string Login,
        IReadOnlyList<string> Funcoes,
        bool Bloqueada,
        bool DeveTrocarSenha);

    /// <summary>
    /// Dados de um funcionário devolvidos pela API.
    /// </summary>
    /// <param name="Id">Identificador do funcionário.</param>
    /// <param name="Nome">Nome completo.</param>
    /// <param name="Cpf">CPF, quando informado.</param>
    /// <param name="Telefone">Telefone, quando informado.</param>
    /// <param name="Email">E-mail, quando informado.</param>
    /// <param name="Cargo">Cargo, quando informado.</param>
    /// <param name="DataContratacao">Data de contratação, quando informada.</param>
    /// <param name="Ativo">Indica se o funcionário pode acessar o sistema.</param>
    /// <param name="DataCadastro">Data e hora UTC do cadastro.</param>
    /// <param name="DataAtualizacao">Data e hora UTC da última alteração cadastral.</param>
    /// <param name="Conta">Conta de acesso; <c>null</c> quando o funcionário não possui acesso.</param>
    public sealed record FuncionarioResponse(
        Guid Id,
        string Nome,
        string? Cpf,
        string? Telefone,
        string? Email,
        string? Cargo,
        DateOnly? DataContratacao,
        bool Ativo,
        DateTime DataCadastro,
        DateTime? DataAtualizacao,
        ContaAcessoResponse? Conta);
}