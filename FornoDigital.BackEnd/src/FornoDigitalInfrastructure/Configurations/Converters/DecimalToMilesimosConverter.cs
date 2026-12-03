using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FornoDigitalInfrastructure.Configurations.Converters
{
    /// <summary>
    /// Grava quantidades com até três casas decimais como inteiros (milésimos).
    /// Com valores inteiros, o banco consegue somar e comparar as quantidades das ofertas
    /// em uma única instrução atômica.
    /// </summary>
    public sealed class DecimalToMilesimosConverter : ValueConverter<decimal, long>
    {
        /// <summary>
        /// Inicializa o conversor.
        /// </summary>
        public DecimalToMilesimosConverter()
            : base(
                valor => decimal.ToInt64(valor * 1000m),
                milesimos => milesimos / 1000m)
        {
        }
    }
}
