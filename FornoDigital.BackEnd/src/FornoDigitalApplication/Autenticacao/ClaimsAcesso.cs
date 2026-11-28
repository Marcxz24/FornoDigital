namespace FornoDigitalApplication.Autenticacao
{
    /// <summary>
    /// Nomes das informações (claims) próprias do FornoDigital gravadas no cookie de sessão.
    /// </summary>
    public static class ClaimsAcesso
    {
        /// <summary>Identificador do funcionário dono da sessão.</summary>
        public const string FuncionarioId = "funcionario_id";

        /// <summary>Nome do funcionário exibido na interface.</summary>
        public const string Nome = "nome";

        /// <summary>
        /// Indica (<c>true</c>/<c>false</c>) se a pessoa precisa trocar a senha antes de usar o sistema.
        /// </summary>
        public const string DeveTrocarSenha = "deve_trocar_senha";
    }
}