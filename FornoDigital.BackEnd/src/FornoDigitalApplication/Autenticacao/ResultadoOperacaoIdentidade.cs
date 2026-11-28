namespace FornoDigitalApplication.Autenticacao
{
    /// <summary>
    /// Resultado de uma operação feita no ASP.NET Core Identity (criar conta, trocar senha etc.).
    /// </summary>
    /// <param name="Sucesso">Indica se a operação foi concluída.</param>
    /// <param name="Erros">Mensagens de erro, já em português, quando a operação falhou.</param>
    public sealed record ResultadoOperacaoIdentidade(bool Sucesso, IReadOnlyList<string> Erros)
    {
        /// <summary>Cria um resultado de sucesso.</summary>
        public static ResultadoOperacaoIdentidade Ok() => new(true, Array.Empty<string>());

        /// <summary>Cria um resultado de falha com as mensagens informadas.</summary>
        public static ResultadoOperacaoIdentidade Falha(params string[] erros) => new(false, erros);

        /// <summary>
        /// Lança <see cref="ArgumentException"/> com as mensagens de erro quando a operação falhou.
        /// A API converte essa exceção em uma resposta 400 com as mensagens.
        /// </summary>
        public void GarantirSucesso()
        {
            if (!Sucesso)
            {
                throw new ArgumentException(string.Join(" ", Erros));
            }
        }
    }
}