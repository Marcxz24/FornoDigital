namespace FornoDigitalApplication.Autenticacao
{
    /// <summary>
    /// Funções (roles) de acesso aceitas pelo sistema.
    /// Os nomes são gravados nas tabelas do ASP.NET Core Identity e usados nas políticas de autorização.
    /// </summary>
    public static class FuncoesAcesso
    {
        /// <summary>Acesso total, inclusive à gestão de funcionários e permissões.</summary>
        public const string Administrador = "Administrador";

        /// <summary>Gestão operacional da padaria: vendas, clientes, produtos e indicadores.</summary>
        public const string Gerente = "Gerente";

        /// <summary>Operação do caixa: vendas e cadastro de clientes.</summary>
        public const string Caixa = "Caixa";

        /// <summary>Manutenção do catálogo de produtos.</summary>
        public const string Estoquista = "Estoquista";

        /// <summary>
        /// Todas as funções, na ordem em que são exibidas.
        /// </summary>
        public static readonly IReadOnlyList<string> Todas =
            [Administrador, Gerente, Caixa, Estoquista];

        /// <summary>
        /// Converte as funções recebidas para os nomes oficiais, sem diferenciar maiúsculas,
        /// removendo repetições.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Lançada quando nenhuma função é informada ou quando alguma função não existe.
        /// </exception>
        public static IReadOnlyList<string> Normalizar(IEnumerable<string>? funcoes)
        {
            var resultado = new List<string>();

            foreach (var funcao in funcoes ?? Enumerable.Empty<string>())
            {
                var funcaoOficial = Todas.FirstOrDefault(nome =>
                    string.Equals(nome, funcao?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (funcaoOficial is null)
                {
                    throw new ArgumentException($"A função \"{funcao}\" não existe.", nameof(funcoes));
                }

                if (!resultado.Contains(funcaoOficial))
                {
                    resultado.Add(funcaoOficial);
                }
            }

            if (resultado.Count == 0)
            {
                throw new ArgumentException("Informe ao menos uma função de acesso.", nameof(funcoes));
            }

            return resultado;
        }
    }
}