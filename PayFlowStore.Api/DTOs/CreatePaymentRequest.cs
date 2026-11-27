
using System.ComponentModel.DataAnnotations;

namespace PayFlowStore.Api.DTOs
{
    public class CreatePaymentRequest
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Informe um pedido válido.")]
        public int OrderId { get; set; }
    }
}
