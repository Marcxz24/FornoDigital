namespace FornoDigitalApplication.Funcionarios.ListarFuncionariosPaginado
{
    /// <summary>
    /// Filtro de situação aplicado à listagem de funcionários.
    /// </summary>
    public enum FiltroStatusFuncionario
    {
        /// <summary>Ativos e inativos.</summary>
        Todos = 0,

        /// <summary>Somente funcionários ativos.</summary>
        Ativos = 1,

        /// <summary>Somente funcionários desativados.</summary>
        Inativos = 2
    }
}