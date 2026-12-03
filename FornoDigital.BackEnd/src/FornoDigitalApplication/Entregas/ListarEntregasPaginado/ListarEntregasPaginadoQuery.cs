using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalDomain.Enums.Entregas;

namespace FornoDigitalApplication.Entregas.ListarEntregasPaginado
{
    /// <summary>
    /// Campos aceitos para ordenar a listagem de entregas.
    /// </summary>
    public enum OrdenacaoEntrega
    {
        /// <summary>Data de criação (data da venda).</summary>
        DataCriacao = 0,

        /// <summary>Bairro.</summary>
        Bairro = 1,

        /// <summary>Status.</summary>
        Status = 2
    }

    /// <summary>
    /// Consulta uma página de entregas.
    /// </summary>
    /// <param name="Page">Página desejada, iniciando em 1.</param>
    /// <param name="PageSize">Quantidade de registros por página.</param>
    /// <param name="Busca">Termo pesquisado no nome do cliente, na rua e no telefone de contato.</param>
    /// <param name="Status">Filtra pelo status.</param>
    /// <param name="Bairro">Filtra pelo bairro (sem diferenciar acentos e maiúsculas).</param>
    /// <param name="EntregadorId">Filtra pelo entregador.</param>
    /// <param name="SemEntregador">Mostra apenas entregas sem entregador.</param>
    /// <param name="ClienteId">Filtra pelo cliente.</param>
    /// <param name="DataInicioUtc">Início do período (inclusivo, UTC).</param>
    /// <param name="DataFimUtc">Fim do período (exclusivo, UTC).</param>
    /// <param name="OrdenarPor">Campo usado na ordenação.</param>
    /// <param name="Direcao">Direção da ordenação.</param>
    public sealed record ListarEntregasPaginadoQuery(
        int Page = ParametrosPaginacao.PaginaPadrao,
        int PageSize = ParametrosPaginacao.TamanhoPaginaPadrao,
        string? Busca = null,
        StatusEntrega? Status = null,
        string? Bairro = null,
        Guid? EntregadorId = null,
        bool SemEntregador = false,
        Guid? ClienteId = null,
        DateTime? DataInicioUtc = null,
        DateTime? DataFimUtc = null,
        OrdenacaoEntrega OrdenarPor = OrdenacaoEntrega.DataCriacao,
        DirecaoOrdenacao Direcao = DirecaoOrdenacao.Desc);
}
