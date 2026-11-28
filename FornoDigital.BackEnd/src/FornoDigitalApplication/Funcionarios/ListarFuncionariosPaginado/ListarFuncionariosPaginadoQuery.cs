using FornoDigitalApplication.Common.Paginacao;

namespace FornoDigitalApplication.Funcionarios.ListarFuncionariosPaginado
{
    /// <summary>
    /// Consulta uma página de funcionários, com busca, filtro de situação e ordenação opcionais.
    /// </summary>
    /// <param name="Page">Página desejada, iniciando em 1.</param>
    /// <param name="PageSize">Quantidade de registros por página.</param>
    /// <param name="Busca">
    /// Termo pesquisado no nome, no cargo, no e-mail e no login; os dígitos do termo
    /// também são pesquisados no CPF e no telefone.
    /// </param>
    /// <param name="Status">Situação dos funcionários retornados.</param>
    /// <param name="OrdenarPor">Campo usado na ordenação.</param>
    /// <param name="Direcao">Direção da ordenação.</param>
    public sealed record ListarFuncionariosPaginadoQuery(
        int Page = ParametrosPaginacao.PaginaPadrao,
        int PageSize = ParametrosPaginacao.TamanhoPaginaPadrao,
        string? Busca = null,
        FiltroStatusFuncionario Status = FiltroStatusFuncionario.Todos,
        OrdenacaoFuncionario OrdenarPor = OrdenacaoFuncionario.Nome,
        DirecaoOrdenacao Direcao = DirecaoOrdenacao.Asc);
}