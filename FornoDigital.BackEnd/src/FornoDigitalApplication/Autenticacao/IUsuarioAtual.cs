namespace FornoDigitalApplication.Autenticacao
{
    /// <summary>
    /// Informa quem está autenticado na requisição atual.
    /// Usado pela auditoria e pelas regras que dependem do próprio usuário.
    /// </summary>
    public interface IUsuarioAtual
    {
        /// <summary>
        /// Identificador do funcionário autenticado, ou <c>null</c> quando não há sessão
        /// (por exemplo, durante a inicialização da aplicação).
        /// </summary>
        Guid? FuncionarioId { get; }
    }
}