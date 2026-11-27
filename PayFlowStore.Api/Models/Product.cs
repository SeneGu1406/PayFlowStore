
using System.ComponentModel.DataAnnotations;

namespace PayFlowStore.Api.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0.01, 9999999)]
        public decimal Price { get; set; }

        public bool Active { get; set; } = true;
    }
}
