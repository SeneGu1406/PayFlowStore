
using System.ComponentModel.DataAnnotations;

namespace PayFlowStore.Api.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [MaxLength(254)]
        public string CustomerEmail { get; set; } = string.Empty;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "PENDING";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
