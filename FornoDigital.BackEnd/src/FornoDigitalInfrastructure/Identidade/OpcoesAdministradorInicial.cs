namespace FornoDigitalInfrastructure.Identidade
{
    /// <summary>
    /// Dados do primeiro administrador, lidos da seção <c>AdministradorInicial</c> da configuração.
    /// Devem ser informados por User Secrets (desenvolvimento) ou variáveis de ambiente (produção),
    /// nunca em arquivos versionados.
    /// </summary>
    public sealed class OpcoesAdministradorInicial
    {
        /// <summary>Nome da seção de configuração.</summary>
        public const string Secao = "AdministradorInicial";

        /// <summary>Nome do funcionário administrador.</summary>
        public string? Nome { get; set; }

        /// <summary>Login do administrador.</summary>
        public string? Login { get; set; }

        /// <summary>Senha temporária; a troca é exigida no primeiro acesso.</summary>
        public string? Senha { get; set; }
    }
}