namespace FornoDigitalDomain.Common
{
    /// <summary>
    /// Regras simples de texto compartilhadas pelas entidades: obrigatoriedade, tamanho e remoção de espaços.
    /// </summary>
    internal static class ValidacaoTexto
    {
        /// <summary>
        /// Retorna o texto sem espaços externos, exigindo conteúdo e respeitando o tamanho máximo.
        /// </summary>
        /// <exception cref="ArgumentException">Texto vazio ou maior que o permitido.</exception>
        public static string Obrigatorio(string? valor, int tamanhoMaximo, string descricao, string parametro)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ArgumentException($"{descricao} é obrigatório.", parametro);
            }

            var texto = valor.Trim();

            if (texto.Length > tamanhoMaximo)
            {
                throw new ArgumentException(
                    $"{descricao} deve ter no máximo {tamanhoMaximo} caracteres.",
                    parametro);
            }

            return texto;
        }

        /// <summary>
        /// Retorna o texto sem espaços externos ou <c>null</c> quando vazio, respeitando o tamanho máximo.
        /// </summary>
        /// <exception cref="ArgumentException">Texto maior que o permitido.</exception>
        public static string? Opcional(string? valor, int tamanhoMaximo, string descricao, string parametro)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return null;
            }

            var texto = valor.Trim();

            if (texto.Length > tamanhoMaximo)
            {
                throw new ArgumentException(
                    $"{descricao} deve ter no máximo {tamanhoMaximo} caracteres.",
                    parametro);
            }

            return texto;
        }

        /// <summary>
        /// Garante que o valor monetário seja positivo e tenha no máximo duas casas decimais.
        /// </summary>
        public static void ValidarValorMonetario(decimal valor, string descricao, string parametro, bool permitirZero = false)
        {
            if (valor < 0 || (!permitirZero && valor == 0))
            {
                throw new ArgumentOutOfRangeException(
                    parametro,
                    permitirZero ? $"{descricao} não pode ser negativo." : $"{descricao} deve ser maior que zero.");
            }

            if (valor != decimal.Round(valor, 2))
            {
                throw new ArgumentOutOfRangeException(
                    parametro,
                    $"{descricao} deve ter no máximo duas casas decimais.");
            }
        }

        /// <summary>
        /// Garante que a quantidade seja positiva e tenha no máximo três casas decimais.
        /// </summary>
        public static void ValidarQuantidade(decimal quantidade, string descricao, string parametro)
        {
            if (quantidade <= 0)
            {
                throw new ArgumentOutOfRangeException(parametro, $"{descricao} deve ser maior que zero.");
            }

            if (quantidade != decimal.Round(quantidade, 3))
            {
                throw new ArgumentOutOfRangeException(
                    parametro,
                    $"{descricao} deve ter no máximo três casas decimais.");
            }
        }
    }
}
