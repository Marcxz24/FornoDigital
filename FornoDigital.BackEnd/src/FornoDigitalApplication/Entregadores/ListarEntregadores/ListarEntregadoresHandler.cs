using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Repositories.Entregas;

namespace FornoDigitalApplication.Entregadores.ListarEntregadores
{
    /// <summary>
    /// Lista os entregadores ordenados por nome. A lista é curta, por isso não é paginada.
    /// </summary>
    public sealed class ListarEntregadoresHandler
    {
        private readonly IEntregadorRepository _entregadorRepository;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public ListarEntregadoresHandler(IEntregadorRepository entregadorRepository)
        {
            _entregadorRepository = entregadorRepository;
        }

        /// <summary>
        /// Retorna os entregadores.
        /// </summary>
        /// <param name="somenteAtivos">Quando <c>true</c>, omite os inativos.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        public Task<IReadOnlyList<Entregador>> ListarAsync(bool somenteAtivos, CancellationToken cancellationToken = default)
        {
            return _entregadorRepository.ListarAsync(somenteAtivos, cancellationToken);
        }
    }
}
