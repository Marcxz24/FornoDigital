namespace FornoDigitalApplication.Funcionarios.EditarFuncionario
{
    /// <summary>
    /// Novos dados cadastrais de um funcionário. Dados opcionais enviados como <c>null</c> são removidos.
    /// </summary>
    /// <param name="Id">Identificador do funcionário editado.</param>
    /// <param name="Nome">Nome completo. Obrigatório.</param>
    /// <param name="Cpf">CPF com 11 dígitos. Opcional.</param>
    /// <param name="Telefone">Telefone de contato. Opcional.</param>
    /// <param name="Email">E-mail de contato. Opcional.</param>
    /// <param name="Cargo">Cargo descritivo. Opcional.</param>
    /// <param name="DataContratacao">Data de contratação. Opcional.</param>
    public sealed record EditarFuncionarioCommand(
        Guid Id,
        string Nome,
        string? Cpf,
        string? Telefone,
        string? Email,
        string? Cargo,
        DateOnly? DataContratacao);
}