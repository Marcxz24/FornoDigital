using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Fidelidade.ListarClientesFidelidade;
using FornoDigitalApplication.Fidelidade.ObterExtratoFidelidade;

namespace FornoDigitalApplication.Fidelidade.Comum
{
    /// <summary>
    /// Contrato de leitura do programa de fidelidade.
    /// </summary>
    public interface IFidelidadeConsultaRepository
    {
        /// <summary>Retorna uma página de clientes com o saldo de pontos.</summary>
        Task<ResultadoPaginado<ClienteFidelidadeItem>> ListarClientesAsync(
            ListarClientesFidelidadeQuery query,
            CancellationToken cancellationToken = default);

        /// <summary>Retorna nome e saldo do cliente, ou <c>null</c> quando ele não existe.</summary>
        Task<ClienteFidelidadeItem?> ObterClienteAsync(Guid clienteId, CancellationToken cancellationToken = default);

        /// <summary>Retorna uma página das movimentações do cliente, das mais recentes para as mais antigas.</summary>
        Task<ResultadoPaginado<MovimentacaoPontosItem>> ListarMovimentacoesAsync(
            Guid clienteId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default);
    }
}
