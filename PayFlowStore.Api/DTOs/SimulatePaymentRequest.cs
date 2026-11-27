using System.ComponentModel.DataAnnotations;

namespace PayFlowStore.Api.DTOs
{
    public class SimulatePaymentRequest
    {
        [Required]
        public string Action { get; set; } = string.Empty;
    }
}