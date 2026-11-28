using FornoDigitalApplication.Autenticacao;

namespace FornoDigitalApi.Autorizacao
{
    /// <summary>
    /// Políticas de autorização da API e as funções que atendem cada uma.
    /// É a fonte única da matriz de permissões: as políticas são registradas a partir
    /// dela e a lista de permissões enviada ao frontend também é calculada a partir dela.
    /// </summary>
    public static class PoliticasAcesso
    {
        /// <summary>Qualquer pessoa autenticada, mesmo que precise trocar a senha.</summary>
        public const string SessaoAutenticada = "SessaoAutenticada";

        /// <summary>Cadastrar, editar, ativar/desativar funcionários e gerenciar contas e funções.</summary>
        public const string GerenciarFuncionarios = "GerenciarFuncionarios";

        /// <summary>Consultar a lista e os dados dos funcionários.</summary>
        public const string ConsultarFuncionarios = "ConsultarFuncionarios";

        /// <summary>Consultar os indicadores e a visão geral.</summary>
        public const string VisualizarIndicadores = "VisualizarIndicadores";

        /// <summary>Registrar e consultar vendas.</summary>
        public const string OperarVendas = "OperarVendas";

        /// <summary>Consultar clientes.</summary>
        public const string ConsultarClientes = "ConsultarClientes";

        /// <summary>Cadastrar e editar clientes.</summary>
        public const string EditarClientes = "EditarClientes";

        /// <summary>Excluir clientes.</summary>
        public const string ExcluirClientes = "ExcluirClientes";

        /// <summary>Consultar produtos.</summary>
        public const string ConsultarProdutos = "ConsultarProdutos";

        /// <summary>Cadastrar e editar produtos, inclusive os códigos de barras.</summary>
        public const string EditarProdutos = "EditarProdutos";

        /// <summary>Tornar produtos disponíveis ou indisponíveis para venda.</summary>
        public const string AlterarDisponibilidadeProdutos = "AlterarDisponibilidadeProdutos";

        /// <summary>
        /// Funções que atendem cada política.
        /// </summary>
        public static readonly IReadOnlyDictionary<string, string[]> FuncoesPorPolitica =
            new Dictionary<string, string[]>
            {
                [GerenciarFuncionarios] = [FuncoesAcesso.Administrador],
                [ConsultarFuncionarios] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente],
                [VisualizarIndicadores] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente],
                [OperarVendas] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente, FuncoesAcesso.Caixa],
                [ConsultarClientes] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente, FuncoesAcesso.Caixa],
                [EditarClientes] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente, FuncoesAcesso.Caixa],
                [ExcluirClientes] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente],
                [ConsultarProdutos] =
                [
                    FuncoesAcesso.Administrador,
                    FuncoesAcesso.Gerente,
                    FuncoesAcesso.Caixa,
                    FuncoesAcesso.Estoquista
                ],
                [EditarProdutos] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente, FuncoesAcesso.Estoquista],
                [AlterarDisponibilidadeProdutos] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente]
            };

        /// <summary>
        /// Calcula as permissões (nomes das políticas) atendidas pelas funções informadas.
        /// Enquanto a troca de senha for obrigatória, nenhuma permissão é concedida.
        /// </summary>
        public static IReadOnlyList<string> ObterPermissoes(IEnumerable<string> funcoes, bool deveTrocarSenha)
        {
            if (deveTrocarSenha)
            {
                return Array.Empty<string>();
            }

            var funcoesDoUsuario = funcoes.ToHashSet(StringComparer.OrdinalIgnoreCase);

            return FuncoesPorPolitica
                .Where(politica => politica.Value.Any(funcoesDoUsuario.Contains))
                .Select(politica => politica.Key)
                .ToList();
        }
    }
}