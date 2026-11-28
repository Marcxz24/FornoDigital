namespace FornoDigitalApi.Contracts.Autenticacao
{
    /// <summary>
    /// Dados da sessão atual usados pelo frontend para montar o menu e as ações permitidas.
    /// Não contém senha, hash nem o cookie de sessão.
    /// </summary>
    /// <param name="FuncionarioId">Identificador do funcionário autenticado.</param>
    /// <param name="Nome">Nome do funcionário.</param>
    /// <param name="Login">Login da conta.</param>
    /// <param name="Funcoes">Funções de acesso da conta.</param>
    /// <param name="Permissoes">Políticas atendidas pelas funções; vazio enquanto a troca de senha for obrigatória.</param>
    /// <param name="DeveTrocarSenha">Indica se a troca de senha é obrigatória antes de continuar.</param>
    public sealed record SessaoUsuarioResponse(
        Guid FuncionarioId,
        string Nome,
        string Login,
        IReadOnlyList<string> Funcoes,
        IReadOnlyList<string> Permissoes,
        bool DeveTrocarSenha);
}