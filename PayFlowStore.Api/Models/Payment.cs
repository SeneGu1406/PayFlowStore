
using System.ComponentModel.DataAnnotations;

namespace PayFlowStore.Api.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;

        [MaxLength(50)]
        public string Gateway { get; set; } = "JuntosSeFaz";

        [MaxLength(100)]
        public string? GatewayTransactionId { get; set; }

        public decimal Amount { get; set; }

        [MaxLength(30)]
        public string Method { get; set; } = "pix";

        [MaxLength(30)]
        public string Status { get; set; } = "PENDING";

        [MaxLength(500)]
        public string? PixCode { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
