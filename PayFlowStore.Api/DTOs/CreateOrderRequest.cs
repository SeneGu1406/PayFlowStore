
using System.ComponentModel.DataAnnotations;

namespace PayFlowStore.Api.DTOs
{
    public class CreateOrderRequest
    {
        [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
        [StringLength(120)]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(254)]
        public string CustomerEmail { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Informe um produto válido.")]
        public int ProductId { get; set; }

        [Range(1, 100,
            ErrorMessage = "A quantidade deve estar entre 1 e 100.")]
        public int Quantity { get; set; }
    }
}
