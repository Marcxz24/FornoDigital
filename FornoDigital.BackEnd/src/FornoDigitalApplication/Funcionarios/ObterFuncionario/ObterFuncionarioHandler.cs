using FornoDigitalApplication.Funcionarios.Comum;

namespace FornoDigitalApplication.Funcionarios.ObterFuncionario
{
    /// <summary>
    /// Consulta um funcionário pelo identificador, junto com a situação da conta de acesso.
    /// </summary>
    public sealed class ObterFuncionarioHandler
    {
        private readonly IFuncionarioConsultaRepository _funcionarioConsultaRepository;

        /// <summary>
        /// Inicializa o handler com o repositório de leitura de funcionários.
        /// </summary>
        public ObterFuncionarioHandler(IFuncionarioConsultaRepository funcionarioConsultaRepository)
        {
            _funcionarioConsultaRepository = funcionarioConsultaRepository;
        }

        /// <summary>
        /// Retorna o funcionário encontrado, ou <c>null</c> quando ele não existe.
        /// </summary>
        public Task<FuncionarioDetalhe?> ObterAsync(Guid id, CancellationToken cancellationToken = default) =>
            _funcionarioConsultaRepository.ObterPorIdAsync(id, cancellationToken);
    }
}