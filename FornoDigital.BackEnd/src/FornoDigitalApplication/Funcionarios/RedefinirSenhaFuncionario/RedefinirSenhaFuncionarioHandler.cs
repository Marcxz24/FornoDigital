using FornoDigitalApplication.Autenticacao;
using FornoDigitalDomain.Repositories.Funcionarios;

namespace FornoDigitalApplication.Funcionarios.RedefinirSenhaFuncionario
{
    /// <summary>
    /// Define uma senha temporária para outro funcionário (por exemplo, quando ele esqueceu a senha).
    /// A própria senha deve ser trocada pela opção "Alterar senha", que confere a senha atual.
    /// </summary>
    public sealed class RedefinirSenhaFuncionarioHandler
    {
        private readonly IFuncionarioRepository _funcionarioRepository;
        private readonly IServicoIdentidade _servicoIdentidade;
        private readonly IUsuarioAtual _usuarioAtual;

        /// <summary>
        /// Inicializa o handler com suas dependências.
        /// </summary>
        public RedefinirSenhaFuncionarioHandler(
            IFuncionarioRepository funcionarioRepository,
            IServicoIdentidade servicoIdentidade,
            IUsuarioAtual usuarioAtual)
        {
            _funcionarioRepository = funcionarioRepository;
            _servicoIdentidade = servicoIdentidade;
            _usuarioAtual = usuarioAtual;
        }

        /// <summary>
        /// Executa a redefinição de senha.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Funcionário não encontrado.</exception>
        /// <exception cref="InvalidOperationException">Funcionário sem conta ou tentativa de redefinir a própria senha.</exception>
        /// <exception cref="ArgumentException">Senha fora da política.</exception>
        public async Task RedefinirAsync(
            RedefinirSenhaFuncionarioCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var funcionario = await _funcionarioRepository.ObterPorIdAsync(command.FuncionarioId, cancellationToken)
                ?? throw new KeyNotFoundException("Funcionário não encontrado.");

            if (_usuarioAtual.FuncionarioId == funcionario.Id)
            {
                throw new InvalidOperationException(
                    "Para trocar a sua própria senha, use a opção Alterar senha.");
            }

            if (!await _servicoIdentidade.PossuiContaAsync(funcionario.Id, cancellationToken))
            {
                throw new InvalidOperationException("O funcionário ainda não possui conta de acesso.");
            }

            var resultado = await _servicoIdentidade.RedefinirSenhaAsync(funcionario.Id, command.NovaSenha);
            resultado.GarantirSucesso();
        }
    }
}