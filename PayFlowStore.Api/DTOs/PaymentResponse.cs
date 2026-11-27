
namespace PayFlowStore.Api.DTOs
{
    public class PaymentResponse
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string Gateway { get; set; } = string.Empty;

        public string? GatewayTransactionId { get; set; }

        public decimal Amount { get; set; }

        public string Method { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string? PixCode { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
