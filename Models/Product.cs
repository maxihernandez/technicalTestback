using System.ComponentModel.DataAnnotations;

namespace technical_tests_backend_ssr.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? Description { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        public int Stock { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        // Relaciones
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;
        
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}