namespace FornoDigitalApplication.Autenticacao
{
    /// <summary>
    /// Situações possíveis de uma tentativa de login.
    /// </summary>
    public enum StatusLogin
    {
        /// <summary>Credenciais corretas; a sessão foi criada.</summary>
        Sucesso = 0,

        /// <summary>Usuário inexistente ou senha incorreta.</summary>
        CredenciaisInvalidas = 1,

        /// <summary>Conta bloqueada temporariamente por excesso de tentativas.</summary>
        Bloqueado = 2,

        /// <summary>Senha correta, mas o funcionário está desativado.</summary>
        Inativo = 3
    }

    /// <summary>
    /// Dados da sessão de um funcionário autenticado. Não contém senha nem hash.
    /// </summary>
    /// <param name="FuncionarioId">Identificador do funcionário.</param>
    /// <param name="Nome">Nome do funcionário.</param>
    /// <param name="Login">Nome de usuário da conta.</param>
    /// <param name="Funcoes">Funções de acesso da conta.</param>
    /// <param name="DeveTrocarSenha">Indica se a troca de senha é obrigatória antes de continuar.</param>
    public sealed record SessaoUsuario(
        Guid FuncionarioId,
        string Nome,
        string Login,
        IReadOnlyList<string> Funcoes,
        bool DeveTrocarSenha);

    /// <summary>
    /// Resultado de uma tentativa de login.
    /// </summary>
    /// <param name="Status">Situação da tentativa.</param>
    /// <param name="Sessao">Dados da sessão; preenchido somente quando o login foi aceito.</param>
    public sealed record ResultadoLogin(StatusLogin Status, SessaoUsuario? Sessao)
    {
        /// <summary>Cria o resultado de um login aceito.</summary>
        public static ResultadoLogin Sucesso(SessaoUsuario sessao) => new(StatusLogin.Sucesso, sessao);

        /// <summary>Cria o resultado de credenciais inválidas.</summary>
        public static ResultadoLogin CredenciaisInvalidas() => new(StatusLogin.CredenciaisInvalidas, null);

        /// <summary>Cria o resultado de conta bloqueada temporariamente.</summary>
        public static ResultadoLogin Bloqueado() => new(StatusLogin.Bloqueado, null);

        /// <summary>Cria o resultado de funcionário desativado.</summary>
        public static ResultadoLogin Inativo() => new(StatusLogin.Inativo, null);
    }
}