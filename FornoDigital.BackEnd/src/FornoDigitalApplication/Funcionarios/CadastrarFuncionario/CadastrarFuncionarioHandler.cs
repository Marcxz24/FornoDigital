using FornoDigitalApplication.Autenticacao;
using FornoDigitalDomain.Entities.Funcionarios;
using FornoDigitalDomain.Repositories.Funcionarios;

namespace FornoDigitalApplication.Funcionarios.CadastrarFuncionario
{
    /// <summary>
    /// Cadastra um funcionário. Quando a conta de acesso é informada, o funcionário
    /// e a conta são gravados juntos: se a conta falhar, nada é gravado.
    /// </summary>
    public sealed class CadastrarFuncionarioHandler
    {
        private readonly IFuncionarioRepository _funcionarioRepository;
        private readonly IServicoIdentidade _servicoIdentidade;

        /// <summary>
        /// Inicializa o handler com o repositório de funcionários e o serviço de identidade.
        /// </summary>
        public CadastrarFuncionarioHandler(
            IFuncionarioRepository funcionarioRepository,
            IServicoIdentidade servicoIdentidade)
        {
            _funcionarioRepository = funcionarioRepository;
            _servicoIdentidade = servicoIdentidade;
        }

        /// <summary>
        /// Executa o cadastro e retorna o identificador do funcionário criado.
        /// </summary>
        /// <exception cref="ArgumentException">Dados inválidos, função inexistente ou senha fora da política.</exception>
        /// <exception cref="InvalidOperationException">CPF já cadastrado para outro funcionário.</exception>
        public async Task<Guid> CadastrarAsync(
            CadastrarFuncionarioCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var funcionario = new Funcionario(
                nome: command.Nome,
                cpf: command.Cpf,
                telefone: command.Telefone,
                email: command.Email,
                cargo: command.Cargo,
                dataContratacao: command.DataContratacao);

            if (funcionario.Cpf is not null &&
                await _funcionarioRepository.ExisteCpfAsync(funcionario.Cpf, null, cancellationToken))
            {
                throw new InvalidOperationException("Já existe um funcionário cadastrado com este CPF.");
            }

            if (command.Conta is null)
            {
                await _funcionarioRepository.AdicionarAsync(funcionario, cancellationToken);
                return funcionario.Id;
            }

            var conta = command.Conta with
            {
                Funcoes = FuncoesAcesso.Normalizar(command.Conta.Funcoes)
            };

            var resultado = await _servicoIdentidade.CadastrarComContaAsync(
                funcionario,
                conta,
                cancellationToken);

            resultado.GarantirSucesso();

            return funcionario.Id;
        }
    }
}