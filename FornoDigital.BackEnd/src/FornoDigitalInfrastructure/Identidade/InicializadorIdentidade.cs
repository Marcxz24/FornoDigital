using FornoDigitalApplication.Autenticacao;
using FornoDigitalDomain.Entities.Funcionarios;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FornoDigitalInfrastructure.Identidade
{
    /// <summary>
    /// Prepara a autenticação ao iniciar a API: cria as funções de acesso que ainda não existem
    /// e, somente quando não há nenhum administrador ativo, cria o primeiro administrador
    /// a partir da configuração segura (User Secrets ou variáveis de ambiente).
    /// </summary>
    public sealed class InicializadorIdentidade
    {
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly IServicoIdentidade _servicoIdentidade;
        private readonly IConfiguration _configuration;
        private readonly ILogger<InicializadorIdentidade> _logger;

        /// <summary>
        /// Inicializa o serviço com suas dependências.
        /// </summary>
        public InicializadorIdentidade(
            RoleManager<IdentityRole<Guid>> roleManager,
            IServicoIdentidade servicoIdentidade,
            IConfiguration configuration,
            ILogger<InicializadorIdentidade> logger)
        {
            _roleManager = roleManager;
            _servicoIdentidade = servicoIdentidade;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Executa a inicialização. Pode ser chamada a cada partida da API sem duplicar dados.
        /// </summary>
        public async Task InicializarAsync(CancellationToken cancellationToken = default)
        {
            await CriarFuncoesAsync();

            if (await _servicoIdentidade.ContarAdministradoresAtivosAsync(cancellationToken) > 0)
            {
                return;
            }

            var opcoes = _configuration
                .GetSection(OpcoesAdministradorInicial.Secao)
                .Get<OpcoesAdministradorInicial>();

            if (opcoes is null ||
                string.IsNullOrWhiteSpace(opcoes.Nome) ||
                string.IsNullOrWhiteSpace(opcoes.Login) ||
                string.IsNullOrEmpty(opcoes.Senha))
            {
                _logger.LogWarning(
                    "Nenhum administrador ativo foi encontrado. Configure {Secao}:Nome, {Secao}:Login e {Secao}:Senha " +
                    "com User Secrets ou variáveis de ambiente para criar o primeiro administrador.",
                    OpcoesAdministradorInicial.Secao,
                    OpcoesAdministradorInicial.Secao,
                    OpcoesAdministradorInicial.Secao);

                return;
            }

            var funcionario = new Funcionario(
                nome: opcoes.Nome,
                cpf: null,
                telefone: null,
                email: null,
                cargo: FuncoesAcesso.Administrador,
                dataContratacao: null);

            var resultado = await _servicoIdentidade.CadastrarComContaAsync(
                funcionario,
                new DadosContaAcesso(opcoes.Login, opcoes.Senha, [FuncoesAcesso.Administrador]),
                cancellationToken);

            if (!resultado.Sucesso)
            {
                // A senha nunca é registrada no log; apenas os motivos da recusa.
                _logger.LogError(
                    "Não foi possível criar o administrador inicial: {Erros}",
                    string.Join(" ", resultado.Erros));

                return;
            }

            _logger.LogInformation(
                "Administrador inicial {Login} criado. A troca de senha será exigida no primeiro acesso; " +
                "remova a senha da configuração depois disso.",
                opcoes.Login);
        }

        /// <summary>
        /// Cria as funções de <see cref="FuncoesAcesso.Todas"/> que ainda não existem.
        /// </summary>
        private async Task CriarFuncoesAsync()
        {
            foreach (var funcao in FuncoesAcesso.Todas)
            {
                if (await _roleManager.RoleExistsAsync(funcao))
                {
                    continue;
                }

                var resultado = await _roleManager.CreateAsync(new IdentityRole<Guid>(funcao)
                {
                    Id = Guid.NewGuid()
                });

                if (!resultado.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Não foi possível criar a função {funcao}: " +
                        string.Join(" ", resultado.Errors.Select(erro => erro.Description)));
                }
            }
        }
    }
}