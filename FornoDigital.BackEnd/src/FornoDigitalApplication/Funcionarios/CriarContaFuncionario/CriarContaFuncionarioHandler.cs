using FornoDigitalApplication.Autenticacao;
using FornoDigitalDomain.Repositories.Funcionarios;

namespace FornoDigitalApplication.Funcionarios.CriarContaFuncionario
{
	/// <summary>
	/// Cria a conta de acesso de um funcionário ativo que ainda não possui conta.
	/// </summary>
	public sealed class CriarContaFuncionarioHandler
	{
		private readonly IFuncionarioRepository _funcionarioRepository;
		private readonly IServicoIdentidade _servicoIdentidade;

		/// <summary>
		/// Inicializa o handler com suas dependências.
		/// </summary>
		public CriarContaFuncionarioHandler(
			IFuncionarioRepository funcionarioRepository,
			IServicoIdentidade servicoIdentidade)
		{
			_funcionarioRepository = funcionarioRepository;
			_servicoIdentidade = servicoIdentidade;
		}

		/// <summary>
		/// Executa a criação da conta.
		/// </summary>
		/// <exception cref="KeyNotFoundException">Funcionário não encontrado.</exception>
		/// <exception cref="InvalidOperationException">Funcionário inativo ou que já possui conta.</exception>
		/// <exception cref="ArgumentException">Login, senha ou funções inválidos.</exception>
		public async Task CriarAsync(
			CriarContaFuncionarioCommand command,
			CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(command);

			var funcionario = await _funcionarioRepository.ObterPorIdAsync(command.FuncionarioId, cancellationToken)
				?? throw new KeyNotFoundException("Funcionário não encontrado.");

			if (!funcionario.Ativo)
			{
				throw new InvalidOperationException("Ative o funcionário antes de criar a conta de acesso.");
			}

			if (await _servicoIdentidade.PossuiContaAsync(funcionario.Id, cancellationToken))
			{
				throw new InvalidOperationException("Este funcionário já possui conta de acesso.");
			}

			var conta = new DadosContaAcesso(
				command.Login,
				command.Senha,
				FuncoesAcesso.Normalizar(command.Funcoes));

			var resultado = await _servicoIdentidade.CriarContaAsync(funcionario.Id, conta, cancellationToken);
			resultado.GarantirSucesso();
		}
	}
}