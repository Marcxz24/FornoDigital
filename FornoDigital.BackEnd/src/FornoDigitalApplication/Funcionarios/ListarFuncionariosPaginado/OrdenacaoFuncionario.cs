namespace FornoDigitalApplication.Funcionarios.ListarFuncionariosPaginado
{
    /// <summary>
    /// Campos aceitos para ordenar a listagem de funcionários.
    /// O identificador é sempre usado como critério de desempate.
    /// </summary>
    public enum OrdenacaoFuncionario
    {
        /// <summary>Ordena pelo nome.</summary>
        Nome = 0,

        /// <summary>Ordena pelo cargo.</summary>
        Cargo = 1,

        /// <summary>Ordena pela data de cadastro.</summary>
        DataCadastro = 2
    }
}