
using System.ComponentModel.DataAnnotations;

namespace PayFlowStore.Api.DTOs
{
    public class CreateProductRequest
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(typeof(decimal), "0.01", "9999999.00",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "Informe um preço válido.")]
        public decimal Price { get; set; }
    }
}
