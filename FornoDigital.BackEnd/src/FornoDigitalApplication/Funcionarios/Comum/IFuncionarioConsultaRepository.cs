using FornoDigitalApplication.Common.Paginacao;
using FornoDigitalApplication.Funcionarios.ListarFuncionariosPaginado;

namespace FornoDigitalApplication.Funcionarios.Comum
{
    /// <summary>
    /// Contrato de leitura dos funcionários junto com a situação das contas de acesso.
    /// A implementação deve aplicar busca, filtro, ordenação e paginação no banco de dados.
    /// </summary>
    public interface IFuncionarioConsultaRepository
    {
        /// <summary>
        /// Retorna uma página de funcionários conforme os parâmetros já validados.
        /// </summary>
        Task<ResultadoPaginado<FuncionarioDetalhe>> ListarPaginadoAsync(
            ListarFuncionariosPaginadoQuery query,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retorna um funcionário pelo identificador, ou <c>null</c> quando não existe.
        /// </summary>
        Task<FuncionarioDetalhe?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}