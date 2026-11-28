namespace FornoDigitalApi.Contracts.Funcionarios
{
    /// <summary>
    /// Dados enviados para cadastrar um funcionário, com a conta de acesso opcional.
    /// </summary>
    public sealed class CadastrarFuncionarioRequest : FuncionarioDadosRequest
    {
        /// <summary>
        /// Conta de acesso criada junto com o cadastro. Envie <c>null</c> para cadastrar sem acesso ao sistema.
        /// </summary>
        public ContaAcessoRequest? Conta { get; init; }
    }
}