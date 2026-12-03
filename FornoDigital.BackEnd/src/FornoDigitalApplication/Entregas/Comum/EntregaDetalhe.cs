using FornoDigitalDomain.Enums.Entregas;

namespace FornoDigitalApplication.Entregas.Comum
{
    /// <summary>
    /// Dados de uma entrega projetados pela consulta, com o cliente, o valor da venda e o entregador.
    /// </summary>
    public sealed record EntregaDetalhe(
        Guid Id,
        Guid VendaId,
        Guid? ClienteId,
        string? NomeCliente,
        decimal TotalVenda,
        StatusEntrega Status,
        string? Cep,
        string Rua,
        string Numero,
        string? Complemento,
        string Bairro,
        string Cidade,
        string? Referencia,
        string TelefoneContato,
        string? Observacoes,
        Guid? EntregadorId,
        string? NomeEntregador,
        DateTime DataCriacao,
        DateTime? DataInicio,
        DateTime? DataConclusao,
        DateTime? DataCancelamento,
        string? MotivoCancelamento);
}
