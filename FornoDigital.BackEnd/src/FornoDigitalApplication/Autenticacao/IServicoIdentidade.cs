using FornoDigitalDomain.Entities.Funcionarios;

namespace FornoDigitalApplication.Autenticacao
{
    /// <summary>
    /// Operações de autenticação e de contas de acesso.
    /// A implementação usa o ASP.NET Core Identity (hash de senha, bloqueio por tentativas,
    /// funções e cookie de sessão); a camada de aplicação não conhece esses detalhes.
    /// </summary>
    public interface IServicoIdentidade
    {
        /// <summary>
        /// Confere as credenciais e, se forem válidas e o funcionário estiver ativo, cria a sessão.
        /// Tentativas inválidas contam para o bloqueio temporário da conta.
        /// </summary>
        Task<ResultadoLogin> EntrarAsync(
            string login,
            string senha,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Encerra a sessão da requisição atual.
        /// </summary>
        Task SairAsync();

        /// <summary>
        /// Troca a senha do próprio usuário, conferindo a senha atual, e renova a sessão.
        /// Também remove a obrigação de troca de senha.
        /// </summary>
        Task<ResultadoOperacaoIdentidade> AlterarSenhaAsync(
            Guid funcionarioId,
            string senhaAtual,
            string novaSenha);

        /// <summary>
        /// Cadastra o funcionário e cria a conta de acesso em uma única transação:
        /// se a conta não puder ser criada, o funcionário também não é gravado.
        /// </summary>
        Task<ResultadoOperacaoIdentidade> CadastrarComContaAsync(
            Funcionario funcionario,
            DadosContaAcesso conta,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Cria a conta de acesso de um funcionário já cadastrado.
        /// </summary>
        Task<ResultadoOperacaoIdentidade> CriarContaAsync(
            Guid funcionarioId,
            DadosContaAcesso conta,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Indica se o funcionário já possui conta de acesso.
        /// </summary>
        Task<bool> PossuiContaAsync(Guid funcionarioId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retorna as funções da conta do funcionário; vazio quando não há conta.
        /// </summary>
        Task<IReadOnlyList<string>> ObterFuncoesAsync(
            Guid funcionarioId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Substitui as funções da conta do funcionário pelas informadas.
        /// </summary>
        Task<ResultadoOperacaoIdentidade> DefinirFuncoesAsync(
            Guid funcionarioId,
            IReadOnlyList<string> funcoes,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Define uma senha temporária, desbloqueia a conta, encerra as sessões abertas
        /// e exige a troca de senha no próximo acesso.
        /// </summary>
        Task<ResultadoOperacaoIdentidade> RedefinirSenhaAsync(Guid funcionarioId, string novaSenha);

        /// <summary>
        /// Invalida as sessões abertas do funcionário (por exemplo, ao desativá-lo).
        /// </summary>
        Task EncerrarSessoesAsync(Guid funcionarioId);

        /// <summary>
        /// Conta os funcionários ativos que possuem a função Administrador.
        /// </summary>
        Task<int> ContarAdministradoresAtivosAsync(CancellationToken cancellationToken = default);
    }
}