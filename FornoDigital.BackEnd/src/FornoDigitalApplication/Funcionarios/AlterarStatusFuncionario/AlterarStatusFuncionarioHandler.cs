using FornoDigitalApplication.Autenticacao;
using FornoDigitalDomain.Repositories.Funcionarios;

namespace FornoDigitalApplication.Funcionarios.AlterarStatusFuncionario
{
    /// <summary>
    /// Ativa ou desativa um funcionário. Ao desativar, as sessões abertas são encerradas.
    /// Impede que a pessoa desative a si mesma e que o último administrador ativo seja desativado.
    /// </summary>
    public sealed class AlterarStatusFuncionarioHandler
    {
        private readonly IFuncionarioRepository _funcionarioRepository;
        private readonly IServicoIdentidade _servicoIdentidade;
        private readonly IUsuarioAtual _usuarioAtual;

        /// <summary>
        /// Inicializa o handler com suas dependências.
        /// </summary>
        public AlterarStatusFuncionarioHandler(
            IFuncionarioRepository funcionarioRepository,
            IServicoIdentidade servicoIdentidade,
            IUsuarioAtual usuarioAtual)
        {
            _funcionarioRepository = funcionarioRepository;
            _servicoIdentidade = servicoIdentidade;
            _usuarioAtual = usuarioAtual;
        }

        /// <summary>
        /// Executa a alteração de situação.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Funcionário não encontrado.</exception>
        /// <exception cref="InvalidOperationException">Desativação não permitida.</exception>
        public async Task AlterarAsync(
            AlterarStatusFuncionarioCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var funcionario = await _funcionarioRepository.ObterPorIdAsync(command.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Funcionário não encontrado.");

            if (command.Ativo)
            {
                funcionario.Ativar();
                await _funcionarioRepository.AtualizarAsync(funcionario, cancellationToken);
                return;
            }

            if (!funcionario.Ativo)
            {
                return;
            }

            if (_usuarioAtual.FuncionarioId == funcionario.Id)
            {
                throw new InvalidOperationException("Você não pode desativar o seu próprio cadastro.");
            }

            var funcoes = await _servicoIdentidade.ObterFuncoesAsync(funcionario.Id, cancellationToken);

            if (funcoes.Contains(FuncoesAcesso.Administrador) &&
                await _servicoIdentidade.ContarAdministradoresAtivosAsync(cancellationToken) <= 1)
            {
                throw new InvalidOperationException("Não é possível desativar o último administrador ativo.");
            }

            funcionario.Desativar();
            await _funcionarioRepository.AtualizarAsync(funcionario, cancellationToken);

            // Invalida o cookie de sessão que o funcionário ainda tenha aberto.
            await _servicoIdentidade.EncerrarSessoesAsync(funcionario.Id);
        }
    }
}