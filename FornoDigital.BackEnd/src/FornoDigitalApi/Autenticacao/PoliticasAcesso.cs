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

        /// <summary>Consultar entregas e a entrega de uma venda.</summary>
        public const string ConsultarEntregas = "ConsultarEntregas";

        /// <summary>Atribuir entregador e alterar o status das entregas.</summary>
        public const string AtualizarEntregas = "AtualizarEntregas";

        /// <summary>Cadastrar, editar, ativar e desativar entregadores.</summary>
        public const string GerenciarEntregadores = "GerenciarEntregadores";

        /// <summary>Consultar saldo e extrato de pontos dos clientes.</summary>
        public const string ConsultarFidelidade = "ConsultarFidelidade";

        /// <summary>Ajustar manualmente os pontos de um cliente (com justificativa).</summary>
        public const string AjustarPontos = "AjustarPontos";

        /// <summary>Consultar as ofertas do dia.</summary>
        public const string ConsultarOfertas = "ConsultarOfertas";

        /// <summary>Cadastrar, editar e cancelar ofertas do dia.</summary>
        public const string GerenciarOfertas = "GerenciarOfertas";

        /// <summary>Consultar, cadastrar, editar, ativar e desativar cupons e ver o histórico de uso.</summary>
        public const string GerenciarCupons = "GerenciarCupons";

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
                [AlterarDisponibilidadeProdutos] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente],
                [ConsultarEntregas] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente, FuncoesAcesso.Caixa],
                [AtualizarEntregas] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente, FuncoesAcesso.Caixa],
                [GerenciarEntregadores] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente],
                [ConsultarFidelidade] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente, FuncoesAcesso.Caixa],
                [AjustarPontos] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente],
                [ConsultarOfertas] =
                [
                    FuncoesAcesso.Administrador,
                    FuncoesAcesso.Gerente,
                    FuncoesAcesso.Caixa,
                    FuncoesAcesso.Estoquista
                ],
                [GerenciarOfertas] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente],
                [GerenciarCupons] = [FuncoesAcesso.Administrador, FuncoesAcesso.Gerente]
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