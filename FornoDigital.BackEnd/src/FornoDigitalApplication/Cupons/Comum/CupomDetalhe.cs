using FornoDigitalDomain.Enums.Cupons;

namespace FornoDigitalApplication.Cupons.Comum
{
    /// <summary>
    /// Dados de um cupom projetados pela consulta, com o total já concedido e a situação atual.
    /// </summary>
    public sealed record CupomDetalhe(
        Guid Id,
        string Codigo,
        string Descricao,
        TipoDescontoCupom Tipo,
        decimal Valor,
        decimal? ValorMinimoCompra,
        decimal? DescontoMaximo,
        DateTime InicioUtc,
        DateTime FimUtc,
        int? LimiteUtilizacoes,
        int? LimitePorCliente,
        bool Ativo,
        int QuantidadeUtilizada,
        decimal TotalDescontado,
        SituacaoCupom Situacao,
        DateTime DataCriacao);

    /// <summary>
    /// Uso de um cupom em uma venda.
    /// </summary>
    public sealed record UtilizacaoCupomItem(
        Guid Id,
        Guid VendaId,
        Guid? ClienteId,
        string? NomeCliente,
        decimal ValorDesconto,
        DateTime DataCriacao);
}
