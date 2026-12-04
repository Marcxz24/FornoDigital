using System.ComponentModel.DataAnnotations;

namespace FornoDigitalApi.Contracts.Produtos
{
    /// <summary>
    /// Informa se o produto deve ser marcado ou desmarcado como favorito.
    /// </summary>
    public sealed class AlterarFavoritoProdutoRequest
    {
        /// <summary>True para marcar e false para desmarcar o produto como favorito.</summary>
        [Required(ErrorMessage = "Informe se o produto será favorito.")]
        public bool? Favorito { get; init; }
    }
}
