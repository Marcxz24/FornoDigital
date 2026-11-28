using FornoDigitalApplication.Autenticacao;
using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Funcionarios.Comum;
using FornoDigitalApplication.Funcionarios.ListarFuncionariosPaginado;
using FornoDigitalDomain.Entities.Funcionarios;
using FornoDigitalInfrastructure.Data;
using FornoDigitalInfrastructure.Repositories.Comum;
using Microsoft.EntityFrameworkCore;

namespace FornoDigitalInfrastructure.Repositories.Funcionarios
{
    /// <summary>
    /// Implementa as consultas de leitura de funcionários com EF Core e SQLite.
    /// Busca, filtro, ordenação e paginação são executados no banco; em seguida, as contas
    /// e funções da página são carregadas em duas consultas adicionais (sem N+1).
    /// Nenhum dado sensível da conta (hash, carimbo de segurança) é lido.
    /// </summary>
    public sealed class FuncionarioConsultaRepository : IFuncionarioConsultaRepository
    {
        private readonly FornoDigitalDbContext _context;

        /// <summary>
        /// Inicializa o repositório de leitura com o contexto do banco de dados.
        /// </summary>
        public FuncionarioConsultaRepository(FornoDigitalDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<ResultadoPaginado<FuncionarioDetalhe>> ListarPaginadoAsync(
            ListarFuncionariosPaginadoQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var funcionarios = AplicarFiltros(
                _context.Funcionarios.AsNoTracking(),
                query.Busca,
                query.Status);

            // O total considera a busca e o filtro, mas não a paginação.
            var totalCount = await funcionarios.CountAsync(cancellationToken);
            var deslocamento = (long)(query.Page - 1) * query.PageSize;

            // Evita consultar o banco quando a página pedida está além do último registro.
            if (totalCount == 0 || deslocamento >= totalCount)
            {
                return new ResultadoPaginado<FuncionarioDetalhe>(
                    Array.Empty<FuncionarioDetalhe>(),
                    query.Page,
                    query.PageSize,
                    totalCount);
            }

            var pagina = await Ordenar(funcionarios, query.OrdenarPor, query.Direcao)
                .Skip((int)deslocamento)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

            var itens = await MontarDetalhesAsync(pagina, cancellationToken);

            return new ResultadoPaginado<FuncionarioDetalhe>(
                itens,
                query.Page,
                query.PageSize,
                totalCount);
        }

        /// <inheritdoc />
        public async Task<FuncionarioDetalhe?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var funcionario = await _context.Funcionarios
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

            if (funcionario is null)
            {
                return null;
            }

            var detalhes = await MontarDetalhesAsync([funcionario], cancellationToken);

            return detalhes[0];
        }

        /// <summary>
        /// Aplica o filtro de situação e a busca. O termo é procurado no nome, cargo, e-mail e login;
        /// quando possui dígitos, também no CPF e no telefone.
        /// </summary>
        private IQueryable<Funcionario> AplicarFiltros(
            IQueryable<Funcionario> funcionarios,
            string? busca,
            FiltroStatusFuncionario status)
        {
            funcionarios = status switch
            {
                FiltroStatusFuncionario.Ativos => funcionarios.Where(funcionario => funcionario.Ativo),
                FiltroStatusFuncionario.Inativos => funcionarios.Where(funcionario => !funcionario.Ativo),
                _ => funcionarios
            };

            if (busca is null)
            {
                return funcionarios;
            }

            var padraoTexto = PadraoBusca.Contem(busca);
            var digitos = PadraoBusca.ObterDigitos(busca);
            var usuarios = _context.Users.AsNoTracking();

            if (digitos.Length == 0)
            {
                return funcionarios.Where(funcionario =>
                    EF.Functions.Like(funcionario.Nome, padraoTexto, PadraoBusca.CaractereEscape) ||
                    (funcionario.Cargo != null &&
                        EF.Functions.Like(funcionario.Cargo, padraoTexto, PadraoBusca.CaractereEscape)) ||
                    (funcionario.Email != null &&
                        EF.Functions.Like(funcionario.Email, padraoTexto, PadraoBusca.CaractereEscape)) ||
                    usuarios.Any(usuario =>
                        usuario.FuncionarioId == funcionario.Id &&
                        usuario.UserName != null &&
                        EF.Functions.Like(usuario.UserName, padraoTexto, PadraoBusca.CaractereEscape)));
            }

            var padraoDigitos = $"%{digitos}%";

            return funcionarios.Where(funcionario =>
                EF.Functions.Like(funcionario.Nome, padraoTexto, PadraoBusca.CaractereEscape) ||
                (funcionario.Cargo != null &&
                    EF.Functions.Like(funcionario.Cargo, padraoTexto, PadraoBusca.CaractereEscape)) ||
                (funcionario.Email != null &&
                    EF.Functions.Like(funcionario.Email, padraoTexto, PadraoBusca.CaractereEscape)) ||
                usuarios.Any(usuario =>
                    usuario.FuncionarioId == funcionario.Id &&
                    usuario.UserName != null &&
                    EF.Functions.Like(usuario.UserName, padraoTexto, PadraoBusca.CaractereEscape)) ||
                (funcionario.Cpf != null && EF.Functions.Like(funcionario.Cpf, padraoDigitos)) ||
                (funcionario.Telefone != null && EF.Functions.Like(funcionario.Telefone, padraoDigitos)));
        }

        /// <summary>
        /// Aplica a ordenação solicitada e usa o identificador como desempate,
        /// garantindo que nenhum registro se repita ou desapareça entre páginas.
        /// </summary>
        private static IOrderedQueryable<Funcionario> Ordenar(
            IQueryable<Funcionario> funcionarios,
            OrdenacaoFuncionario ordenarPor,
            DirecaoOrdenacao direcao)
        {
            var crescente = direcao == DirecaoOrdenacao.Asc;

            return ordenarPor switch
            {
                OrdenacaoFuncionario.Cargo => crescente
                    ? funcionarios.OrderBy(f => f.Cargo).ThenBy(f => f.Nome).ThenBy(f => f.Id)
                    : funcionarios.OrderByDescending(f => f.Cargo).ThenBy(f => f.Nome).ThenBy(f => f.Id),

                OrdenacaoFuncionario.DataCadastro => crescente
                    ? funcionarios.OrderBy(f => f.DataCriacao).ThenBy(f => f.Id)
                    : funcionarios.OrderByDescending(f => f.DataCriacao).ThenByDescending(f => f.Id),

                _ => crescente
                    ? funcionarios.OrderBy(f => f.Nome).ThenBy(f => f.Id)
                    : funcionarios.OrderByDescending(f => f.Nome).ThenByDescending(f => f.Id)
            };
        }

        /// <summary>
        /// Junta aos funcionários informados a situação das suas contas de acesso e as funções.
        /// </summary>
        private async Task<IReadOnlyList<FuncionarioDetalhe>> MontarDetalhesAsync(
            IReadOnlyList<Funcionario> funcionarios,
            CancellationToken cancellationToken)
        {
            var funcionarioIds = funcionarios.Select(funcionario => funcionario.Id).ToList();

            // Somente os campos necessários: o hash da senha nunca é carregado aqui.
            var contas = await _context.Users
                .AsNoTracking()
                .Where(usuario => funcionarioIds.Contains(usuario.FuncionarioId))
                .Select(usuario => new
                {
                    usuario.Id,
                    usuario.FuncionarioId,
                    usuario.UserName,
                    usuario.LockoutEnd,
                    usuario.DeveTrocarSenha
                })
                .ToListAsync(cancellationToken);

            var usuarioIds = contas.Select(conta => conta.Id).ToList();

            var funcoesPorUsuario = await (
                    from usuarioFuncao in _context.UserRoles.AsNoTracking()
                    join funcao in _context.Roles.AsNoTracking() on usuarioFuncao.RoleId equals funcao.Id
                    where usuarioIds.Contains(usuarioFuncao.UserId)
                    select new { usuarioFuncao.UserId, funcao.Name })
                .ToListAsync(cancellationToken);

            // O SQLite não compara DateTimeOffset nas consultas; o bloqueio é avaliado em memória.
            var agora = DateTimeOffset.UtcNow;

            var contasPorFuncionario = contas.ToDictionary(
                conta => conta.FuncionarioId,
                conta =>
                {
                    var funcoes = funcoesPorUsuario
                        .Where(item => item.UserId == conta.Id && item.Name != null)
                        .Select(item => item.Name!)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    return new ContaAcessoDetalhe(
                        Login: conta.UserName ?? string.Empty,
                        Funcoes: FuncoesAcesso.Todas.Where(funcoes.Contains).ToList(),
                        Bloqueada: conta.LockoutEnd.HasValue && conta.LockoutEnd.Value > agora,
                        DeveTrocarSenha: conta.DeveTrocarSenha);
                });

            return funcionarios
                .Select(funcionario => new FuncionarioDetalhe(
                    Id: funcionario.Id,
                    Nome: funcionario.Nome,
                    Cpf: funcionario.Cpf,
                    Telefone: funcionario.Telefone,
                    Email: funcionario.Email,
                    Cargo: funcionario.Cargo,
                    DataContratacao: funcionario.DataContratacao,
                    Ativo: funcionario.Ativo,
                    DataCriacao: funcionario.DataCriacao,
                    DataAtualizacao: funcionario.DataAtualizacao,
                    Conta: contasPorFuncionario.GetValueOrDefault(funcionario.Id)))
                .ToList();
        }
    }
}