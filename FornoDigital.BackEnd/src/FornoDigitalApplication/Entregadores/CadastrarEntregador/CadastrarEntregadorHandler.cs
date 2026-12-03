using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Repositories.Entregas;

namespace FornoDigitalApplication.Entregadores.CadastrarEntregador
{
    /// <summary>
    /// Dados de um novo entregador. Entregadores não possuem acesso ao sistema.
    /// </summary>
    public sealed record CadastrarEntregadorCommand(string Nome, string? Telefone);

    /// <summary>
    /// Cadastra um entregador ativo.
    /// </summary>
    public sealed class CadastrarEntregadorHandler
    {
        private readonly IEntregadorRepository _entregadorRepository;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public CadastrarEntregadorHandler(IEntregadorRepository entregadorRepository)
        {
            _entregadorRepository = entregadorRepository;
        }

        /// <summary>
        /// Cadastra o entregador.
        /// </summary>
        /// <exception cref="ArgumentException">Nome ou telefone inválidos.</exception>
        /// <exception cref="InvalidOperationException">Já existe entregador com o mesmo nome.</exception>
        public async Task<Entregador> CadastrarAsync(
            CadastrarEntregadorCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var entregador = new Entregador(command.Nome, command.Telefone);

            if (await _entregadorRepository.ExisteNomeAsync(entregador.Nome, null, cancellationToken))
            {
                throw new InvalidOperationException("Já existe um entregador com este nome.");
            }

            await _entregadorRepository.AdicionarAsync(entregador, cancellationToken);

            return entregador;
        }
    }
}
