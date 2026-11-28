using FornoDigitalApplication.Autenticacao;
using FornoDigitalDomain.Entities.Funcionarios;
using FornoDigitalInfrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Identidade
{
    /// <summary>
    /// Implementa <see cref="IServicoIdentidade"/> com o ASP.NET Core Identity.
    /// O hash das senhas, o bloqueio por tentativas, as funções e o cookie de sessão
    /// são tratados pelo próprio Identity; esta classe apenas aplica as regras do FornoDigital.
    /// </summary>
    public sealed class ServicoIdentidade : IServicoIdentidade
    {
        private const string MensagemSemConta = "O funcionário não possui conta de acesso.";

        private readonly UserManager<UsuarioAplicacao> _userManager;
        private readonly SignInManager<UsuarioAplicacao> _signInManager;
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o serviço com os gerenciadores do Identity e o contexto do banco.
        /// </summary>
        public ServicoIdentidade(
            UserManager<UsuarioAplicacao> userManager,
            SignInManager<UsuarioAplicacao> signInManager,
            FornoDigitalDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        /// <inheritdoc />
        public async Task<ResultadoLogin> EntrarAsync(
            string login,
            string senha,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(senha))
            {
                return ResultadoLogin.CredenciaisInvalidas();
            }

            var usuario = await _userManager.FindByNameAsync(login.Trim());

            if (usuario is null)
            {
                return ResultadoLogin.CredenciaisInvalidas();
            }

            // Confere a senha pelo hash e conta a tentativa para o bloqueio temporário.
            var verificacao = await _signInManager.CheckPasswordSignInAsync(
                usuario,
                senha,
                lockoutOnFailure: true);

            if (verificacao.IsLockedOut)
            {
                return ResultadoLogin.Bloqueado();
            }

            if (!verificacao.Succeeded)
            {
                return ResultadoLogin.CredenciaisInvalidas();
            }

            var funcionario = await _context.Funcionarios
                .AsNoTracking()
                .Where(item => item.Id == usuario.FuncionarioId)
                .Select(item => new { item.Nome, item.Ativo })
                .FirstOrDefaultAsync(cancellationToken);

            // A situação só é informada depois da senha correta,
            // para não revelar dados da conta a quem não conhece a senha.
            if (funcionario is null || !funcionario.Ativo)
            {
                return ResultadoLogin.Inativo();
            }

            await _signInManager.SignInAsync(usuario, isPersistent: false);

            var funcoes = await _userManager.GetRolesAsync(usuario);

            return ResultadoLogin.Sucesso(new SessaoUsuario(
                FuncionarioId: usuario.FuncionarioId,
                Nome: funcionario.Nome,
                Login: usuario.UserName ?? string.Empty,
                Funcoes: OrdenarFuncoes(funcoes),
                DeveTrocarSenha: usuario.DeveTrocarSenha));
        }

        /// <inheritdoc />
        public Task SairAsync() => _signInManager.SignOutAsync();

        /// <inheritdoc />
        public async Task<ResultadoOperacaoIdentidade> AlterarSenhaAsync(
            Guid funcionarioId,
            string senhaAtual,
            string novaSenha)
        {
            var usuario = await ObterUsuarioAsync(funcionarioId);

            if (usuario is null)
            {
                return ResultadoOperacaoIdentidade.Falha(MensagemSemConta);
            }

            if (string.Equals(senhaAtual, novaSenha, StringComparison.Ordinal))
            {
                return ResultadoOperacaoIdentidade.Falha("A nova senha deve ser diferente da senha atual.");
            }

            var alteracao = await _userManager.ChangePasswordAsync(usuario, senhaAtual, novaSenha);

            if (!alteracao.Succeeded)
            {
                return Converter(alteracao);
            }

            usuario.DeveTrocarSenha = false;

            var atualizacao = await _userManager.UpdateAsync(usuario);

            if (!atualizacao.Succeeded)
            {
                return Converter(atualizacao);
            }

            // A troca de senha invalida o cookie anterior; emite um novo com os dados atualizados.
            await _signInManager.RefreshSignInAsync(usuario);

            return ResultadoOperacaoIdentidade.Ok();
        }

        /// <inheritdoc />
        public async Task<ResultadoOperacaoIdentidade> CadastrarComContaAsync(
            Funcionario funcionario,
            DadosContaAcesso conta,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(funcionario);
            ArgumentNullException.ThrowIfNull(conta);

            // Sem o Commit, o descarte da transação desfaz tudo o que foi gravado nela.
            await using var transacao = await _context.Database.BeginTransactionAsync(cancellationToken);

            _context.Funcionarios.Add(funcionario);
            await _context.SaveChangesAsync(cancellationToken);

            var resultado = await CriarUsuarioAsync(funcionario.Id, conta);

            if (!resultado.Sucesso)
            {
                return resultado;
            }

            await transacao.CommitAsync(cancellationToken);

            return resultado;
        }

        /// <inheritdoc />
        public async Task<ResultadoOperacaoIdentidade> CriarContaAsync(
            Guid funcionarioId,
            DadosContaAcesso conta,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(conta);

            await using var transacao = await _context.Database.BeginTransactionAsync(cancellationToken);

            var resultado = await CriarUsuarioAsync(funcionarioId, conta);

            if (!resultado.Sucesso)
            {
                return resultado;
            }

            await transacao.CommitAsync(cancellationToken);

            return resultado;
        }

        /// <inheritdoc />
        public Task<bool> PossuiContaAsync(Guid funcionarioId, CancellationToken cancellationToken = default) =>
            _userManager.Users.AnyAsync(usuario => usuario.FuncionarioId == funcionarioId, cancellationToken);

        /// <inheritdoc />
        public async Task<IReadOnlyList<string>> ObterFuncoesAsync(
            Guid funcionarioId,
            CancellationToken cancellationToken = default)
        {
            var usuario = await ObterUsuarioAsync(funcionarioId, cancellationToken);

            if (usuario is null)
            {
                return Array.Empty<string>();
            }

            return OrdenarFuncoes(await _userManager.GetRolesAsync(usuario));
        }

        /// <inheritdoc />
        public async Task<ResultadoOperacaoIdentidade> DefinirFuncoesAsync(
            Guid funcionarioId,
            IReadOnlyList<string> funcoes,
            CancellationToken cancellationToken = default)
        {
            var usuario = await ObterUsuarioAsync(funcionarioId, cancellationToken);

            if (usuario is null)
            {
                return ResultadoOperacaoIdentidade.Falha(MensagemSemConta);
            }

            await using var transacao = await _context.Database.BeginTransactionAsync(cancellationToken);

            var funcoesAtuais = await _userManager.GetRolesAsync(usuario);
            var remover = funcoesAtuais.Except(funcoes).ToList();
            var adicionar = funcoes.Except(funcoesAtuais).ToList();

            if (remover.Count > 0)
            {
                var remocao = await _userManager.RemoveFromRolesAsync(usuario, remover);

                if (!remocao.Succeeded)
                {
                    return Converter(remocao);
                }
            }

            if (adicionar.Count > 0)
            {
                var inclusao = await _userManager.AddToRolesAsync(usuario, adicionar);

                if (!inclusao.Succeeded)
                {
                    return Converter(inclusao);
                }
            }

            await transacao.CommitAsync(cancellationToken);

            return ResultadoOperacaoIdentidade.Ok();
        }

        /// <inheritdoc />
        public async Task<ResultadoOperacaoIdentidade> RedefinirSenhaAsync(Guid funcionarioId, string novaSenha)
        {
            var usuario = await ObterUsuarioAsync(funcionarioId);

            if (usuario is null)
            {
                return ResultadoOperacaoIdentidade.Falha(MensagemSemConta);
            }

            // O token é gerado e consumido aqui mesmo; ele nunca sai do servidor.
            var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
            var redefinicao = await _userManager.ResetPasswordAsync(usuario, token, novaSenha);

            if (!redefinicao.Succeeded)
            {
                return Converter(redefinicao);
            }

            usuario.DeveTrocarSenha = true;

            var atualizacao = await _userManager.UpdateAsync(usuario);

            if (!atualizacao.Succeeded)
            {
                return Converter(atualizacao);
            }

            await _userManager.SetLockoutEndDateAsync(usuario, null);
            await _userManager.ResetAccessFailedCountAsync(usuario);

            return ResultadoOperacaoIdentidade.Ok();
        }

        /// <inheritdoc />
        public async Task EncerrarSessoesAsync(Guid funcionarioId)
        {
            var usuario = await ObterUsuarioAsync(funcionarioId);

            if (usuario is not null)
            {
                // Um novo carimbo de segurança invalida os cookies emitidos antes dele.
                await _userManager.UpdateSecurityStampAsync(usuario);
            }
        }

        /// <inheritdoc />
        public Task<int> ContarAdministradoresAtivosAsync(CancellationToken cancellationToken = default)
        {
            var funcaoAdministrador = _userManager.NormalizeName(FuncoesAcesso.Administrador);

            var administradores =
                from usuarioFuncao in _context.UserRoles
                join funcao in _context.Roles on usuarioFuncao.RoleId equals funcao.Id
                join usuario in _context.Users on usuarioFuncao.UserId equals usuario.Id
                join funcionario in _context.Funcionarios on usuario.FuncionarioId equals funcionario.Id
                where funcao.NormalizedName == funcaoAdministrador && funcionario.Ativo
                select usuario.Id;

            return administradores.CountAsync(cancellationToken);
        }

        /// <summary>
        /// Cria o usuário do Identity com a senha informada (gravada como hash) e atribui as funções.
        /// A conta começa exigindo a troca da senha temporária.
        /// </summary>
        private async Task<ResultadoOperacaoIdentidade> CriarUsuarioAsync(Guid funcionarioId, DadosContaAcesso conta)
        {
            var usuario = new UsuarioAplicacao
            {
                Id = Guid.NewGuid(),
                UserName = conta.Login.Trim(),
                FuncionarioId = funcionarioId,
                DeveTrocarSenha = true
            };

            var criacao = await _userManager.CreateAsync(usuario, conta.Senha);

            if (!criacao.Succeeded)
            {
                return Converter(criacao);
            }

            return Converter(await _userManager.AddToRolesAsync(usuario, conta.Funcoes));
        }

        /// <summary>
        /// Busca a conta do funcionário com rastreamento, para permitir alterações pelo Identity.
        /// </summary>
        private Task<UsuarioAplicacao?> ObterUsuarioAsync(
            Guid funcionarioId,
            CancellationToken cancellationToken = default) =>
            _userManager.Users.FirstOrDefaultAsync(
                usuario => usuario.FuncionarioId == funcionarioId,
                cancellationToken);

        /// <summary>
        /// Ordena as funções na mesma ordem de <see cref="FuncoesAcesso.Todas"/>.
        /// </summary>
        private static IReadOnlyList<string> OrdenarFuncoes(IEnumerable<string> funcoes)
        {
            var conjunto = funcoes.ToHashSet(StringComparer.OrdinalIgnoreCase);

            return FuncoesAcesso.Todas.Where(conjunto.Contains).ToList();
        }

        /// <summary>
        /// Converte o resultado do Identity, mantendo as mensagens de erro já traduzidas.
        /// </summary>
        private static ResultadoOperacaoIdentidade Converter(IdentityResult resultado) =>
            resultado.Succeeded
                ? ResultadoOperacaoIdentidade.Ok()
                : ResultadoOperacaoIdentidade.Falha(
                    resultado.Errors.Select(erro => erro.Description).Distinct().ToArray());
    }
}