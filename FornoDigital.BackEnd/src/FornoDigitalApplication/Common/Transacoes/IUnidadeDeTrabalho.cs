namespace FornoDigitalApplication.Common.Transacoes
{
    /// <summary>
    /// Executa um conjunto de gravações em uma única transação de banco de dados:
    /// ou tudo é salvo, ou nada é salvo.
    /// </summary>
    public interface IUnidadeDeTrabalho
    {
        /// <summary>
        /// Executa a operação dentro de uma transação e confirma ao final.
        /// Se a operação lançar uma exceção, todas as gravações feitas nela são desfeitas.
        /// Quando já existe uma transação em andamento, a operação participa dela.
        /// </summary>
        Task<T> ExecutarEmTransacaoAsync<T>(Func<Task<T>> operacao, CancellationToken cancellationToken = default);

        /// <summary>
        /// Versão sem retorno de <see cref="ExecutarEmTransacaoAsync{T}"/>.
        /// </summary>
        Task ExecutarEmTransacaoAsync(Func<Task> operacao, CancellationToken cancellationToken = default);
    }
}
