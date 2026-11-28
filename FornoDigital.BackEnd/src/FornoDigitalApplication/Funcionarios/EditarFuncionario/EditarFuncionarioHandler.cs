using FornoDigitalDomain.Repositories.Funcionarios;

namespace FornoDigitalApplication.Funcionarios.EditarFuncionario
{
    /// <summary>
    /// Atualiza os dados cadastrais de um funcionário. Não altera a conta de acesso.
    /// </summary>
    public sealed class EditarFuncionarioHandler
    {
        private readonly IFuncionarioRepository _funcionarioRepository;

        /// <summary>
        /// Inicializa o handler com o repositório de funcionários.
        /// </summary>
        public EditarFuncionarioHandler(IFuncionarioRepository funcionarioRepository)
        {
            _funcionarioRepository = funcionarioRepository;
        }

        /// <summary>
        /// Executa a edição.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Funcionário não encontrado.</exception>
        /// <exception cref="ArgumentException">Dados inválidos.</exception>
        /// <exception cref="InvalidOperationException">CPF já cadastrado para outro funcionário.</exception>
        public async Task EditarAsync(
            EditarFuncionarioCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var funcionario = await _funcionarioRepository.ObterPorIdAsync(command.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Funcionário não encontrado.");

            funcionario.AtualizarDados(
                nome: command.Nome,
                cpf: command.Cpf,
                telefone: command.Telefone,
                email: command.Email,
                cargo: command.Cargo,
                dataContratacao: command.DataContratacao);

            if (funcionario.Cpf is not null &&
                await _funcionarioRepository.ExisteCpfAsync(funcionario.Cpf, funcionario.Id, cancellationToken))
            {
                throw new InvalidOperationException("Já existe um funcionário cadastrado com este CPF.");
            }

            await _funcionarioRepository.AtualizarAsync(funcionario, cancellationToken);
        }
    }
}