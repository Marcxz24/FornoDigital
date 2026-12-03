using FornoDigitalDomain.Enums.Ofertas;

namespace FornoDigitalApplication.Ofertas.Comum
{
    /// <summary>
    /// Dados de uma oferta projetados pela consulta, com o produto e a situação no momento da consulta.
    /// </summary>
    /// <param name="Id">Oferta.</param>
    /// <param name="Titulo">Título.</param>
    /// <param name="Descricao">Descrição.</param>
    /// <param name="ProdutoId">Produto.</param>
    /// <param name="NomeProduto">Nome do produto.</param>
    /// <param name="PrecoProduto">Preço atual do produto.</param>
    /// <param name="PrecoPromocional">Preço promocional.</param>
    /// <param name="InicioUtc">Início (UTC).</param>
    /// <param name="FimUtc">Encerramento (UTC).</param>
    /// <param name="QuantidadeLimite">Quantidade promocional total.</param>
    /// <param name="QuantidadeVendida">Quantidade já vendida com o preço promocional.</param>
    /// <param name="LimitePorCliente">Limite por cliente.</param>
    /// <param name="Situacao">Situação calculada.</param>
    /// <param name="DataCriacao">Data de cadastro.</param>
    public sealed record OfertaDetalhe(
        Guid Id,
        string Titulo,
        string? Descricao,
        Guid ProdutoId,
        string NomeProduto,
        decimal PrecoProduto,
        decimal PrecoPromocional,
        DateTime InicioUtc,
        DateTime FimUtc,
        decimal? QuantidadeLimite,
        decimal QuantidadeVendida,
        decimal? LimitePorCliente,
        SituacaoOferta Situacao,
        DateTime DataCriacao);
}
