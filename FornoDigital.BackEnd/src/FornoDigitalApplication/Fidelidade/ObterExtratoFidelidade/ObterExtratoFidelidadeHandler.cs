using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Fidelidade.Comum;
using FornoDigitalApplication.Fidelidade.ListarClientesFidelidade;
using FornoDigitalDomain.Enums.Fidelidade;

namespace FornoDigitalApplication.Fidelidade.ObterExtratoFidelidade
{
    /// <summary>
    /// Movimentação de pontos exibida no extrato.
    /// </summary>
    /// <param name="Id">Movimentação.</param>
    /// <param name="Tipo">Acúmulo, resgate ou ajuste manual.</param>
    /// <param name="Pontos">Pontos (positivo credita, negativo debita).</param>
    /// <param name="Descricao">Descrição.</param>
    /// <param name="VendaId">Venda relacionada, quando houver.</param>
    /// <param name="Justificativa">Justificativa do ajuste manual.</param>
    /// <param name="NomeFuncionario">Funcionário que registrou, quando conhecido.</param>
    /// <param name="DataCriacao">Data da movimentação (UTC).</param>
    public sealed record MovimentacaoPontosItem(
        Guid Id,
        TipoMovimentacaoPontos Tipo,
        int Pontos,
        string Descricao,
        Guid? VendaId,
        string? Justificativa,
        string? NomeFuncionario,
        DateTime DataCriacao);

    /// <summary>
    /// Cliente, saldo e uma página das movimentações.
    /// </summary>
    public sealed record ExtratoFidelidade(
        ClienteFidelidadeItem Cliente,
        ResultadoPaginado<MovimentacaoPontosItem> Movimentacoes);

    /// <summary>
    /// Consulta o extrato de pontos de um cliente.
    /// </summary>
    public sealed class ObterExtratoFidelidadeHandler
    {
        private readonly IFidelidadeConsultaRepository _consultaRepository;

        /// <summary>
        /// Inicializa o handler.
        /// </summary>
        public ObterExtratoFidelidadeHandler(IFidelidadeConsultaRepository consultaRepository)
        {
            _consultaRepository = consultaRepository;
        }

        /// <summary>
        /// Retorna o extrato.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Cliente não encontrado.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Paginação inválida.</exception>
        public async Task<ExtratoFidelidade> ObterAsync(
            Guid clienteId,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            ParametrosPaginacao.Validar(page, pageSize);

            var cliente = await _consultaRepository.ObterClienteAsync(clienteId, cancellationToken)
                ?? throw new KeyNotFoundException("Cliente não encontrado.");

            var movimentacoes = await _consultaRepository.ListarMovimentacoesAsync(
                clienteId,
                page,
                pageSize,
                cancellationToken);

            return new ExtratoFidelidade(cliente, movimentacoes);
        }
    }
}
