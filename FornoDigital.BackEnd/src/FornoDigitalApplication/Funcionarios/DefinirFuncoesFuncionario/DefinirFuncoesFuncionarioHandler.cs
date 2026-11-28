using FornoDigitalApplication.Autenticacao;
using FornoDigitalDomain.Repositories.Funcionarios;

namespace FornoDigitalApplication.Funcionarios.DefinirFuncoesFuncionario
{
    /// <summary>
    /// Substitui as funções de acesso de um funcionário.
    /// Impede que a pessoa remova a própria função de Administrador e que o sistema
    /// fique sem nenhum administrador ativo.
    /// </summary>
    public sealed class DefinirFuncoesFuncionarioHandler
    {
        private readonly IFuncionarioRepository _funcionarioRepository;
        private readonly IServicoIdentidade _servicoIdentidade;
        private readonly IUsuarioAtual _usuarioAtual;

        /// <summary>
        /// Inicializa o handler com suas dependências.
        /// </summary>
        public DefinirFuncoesFuncionarioHandler(
            IFuncionarioRepository funcionarioRepository,
            IServicoIdentidade servicoIdentidade,
            IUsuarioAtual usuarioAtual)
        {
            _funcionarioRepository = funcionarioRepository;
            _servicoIdentidade = servicoIdentidade;
            _usuarioAtual = usuarioAtual;
        }

        /// <summary>
        /// Executa a troca de funções. As sessões abertas recebem as novas funções em até um minuto.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Funcionário não encontrado.</exception>
        /// <exception cref="InvalidOperationException">Funcionário sem conta ou alteração não permitida.</exception>
        /// <exception cref="ArgumentException">Nenhuma função ou função inexistente.</exception>
        public async Task DefinirAsync(
            DefinirFuncoesFuncionarioCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var funcionario = await _funcionarioRepository.ObterPorIdAsync(command.FuncionarioId, cancellationToken)
                ?? throw new KeyNotFoundException("Funcionário não encontrado.");

            if (!await _servicoIdentidade.PossuiContaAsync(funcionario.Id, cancellationToken))
            {
                throw new InvalidOperationException("O funcionário ainda não possui conta de acesso.");
            }

            var novasFuncoes = FuncoesAcesso.Normalizar(command.Funcoes);
            var funcoesAtuais = await _servicoIdentidade.ObterFuncoesAsync(funcionario.Id, cancellationToken);

            var removeAdministrador =
                funcoesAtuais.Contains(FuncoesAcesso.Administrador) &&
                !novasFuncoes.Contains(FuncoesAcesso.Administrador);

            if (removeAdministrador)
            {
                if (_usuarioAtual.FuncionarioId == funcionario.Id)
                {
                    throw new InvalidOperationException(
                        "Você não pode remover a sua própria função de Administrador.");
                }

                if (funcionario.Ativo &&
                    await _servicoIdentidade.ContarAdministradoresAtivosAsync(cancellationToken) <= 1)
                {
                    throw new InvalidOperationException(
                        "Não é possível remover a função do último administrador ativo.");
                }
            }

            var resultado = await _servicoIdentidade.DefinirFuncoesAsync(
                funcionario.Id,
                novasFuncoes,
                cancellationToken);

            resultado.GarantirSucesso();
        }
    }
}