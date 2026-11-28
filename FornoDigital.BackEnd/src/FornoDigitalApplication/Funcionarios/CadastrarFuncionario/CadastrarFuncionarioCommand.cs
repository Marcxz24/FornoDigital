using FornoDigitalApplication.Autenticacao;

namespace FornoDigitalApplication.Funcionarios.CadastrarFuncionario
{
    /// <summary>
    /// Dados para cadastrar um funcionário e, opcionalmente, a sua conta de acesso.
    /// </summary>
    /// <param name="Nome">Nome completo. Obrigatório.</param>
    /// <param name="Cpf">CPF com 11 dígitos. Opcional.</param>
    /// <param name="Telefone">Telefone de contato. Opcional.</param>
    /// <param name="Email">E-mail de contato. Opcional.</param>
    /// <param name="Cargo">Cargo descritivo. Opcional.</param>
    /// <param name="DataContratacao">Data de contratação. Opcional.</param>
    /// <param name="Conta">Conta de acesso criada junto com o cadastro; <c>null</c> para cadastrar sem acesso.</param>
    public sealed record CadastrarFuncionarioCommand(
        string Nome,
        string? Cpf,
        string? Telefone,
        string? Email,
        string? Cargo,
        DateOnly? DataContratacao,
        DadosContaAcesso? Conta);
}