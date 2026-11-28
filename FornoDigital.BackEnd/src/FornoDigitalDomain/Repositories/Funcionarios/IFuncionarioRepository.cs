using FornoDigitalDomain.Entities.Funcionarios;

namespace FornoDigitalDomain.Repositories.Funcionarios
{
    /// <summary>
    /// Contrato de persistência dos funcionários.
    /// Não possui exclusão: funcionários são desativados para preservar o histórico.
    /// </summary>
    public interface IFuncionarioRepository
    {
        /// <summary>
        /// Busca um funcionário pelo identificador, com rastreamento para permitir alterações.
        /// </summary>
        /// <returns>O funcionário encontrado ou <c>null</c>.</returns>
        Task<Funcionario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Verifica se já existe outro funcionário com o CPF informado.
        /// </summary>
        /// <param name="cpf">CPF já normalizado, somente com dígitos.</param>
        /// <param name="ignorarFuncionarioId">Funcionário desconsiderado na verificação (usado na edição).</param>
        /// <param name="cancellationToken">Token para cancelar a consulta.</param>
        Task<bool> ExisteCpfAsync(
            string cpf,
            Guid? ignorarFuncionarioId = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Adiciona e salva um novo funcionário.
        /// </summary>
        Task AdicionarAsync(Funcionario funcionario, CancellationToken cancellationToken = default);

        /// <summary>
        /// Salva as alterações de um funcionário existente.
        /// </summary>
        Task AtualizarAsync(Funcionario funcionario, CancellationToken cancellationToken = default);
    }
}