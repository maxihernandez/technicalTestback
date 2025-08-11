using System.ComponentModel.DataAnnotations;

namespace technical_tests_backend_ssr.Models
{
    public class Category
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(200)]
        public string? Description { get; set; }
        
        // Relaciones
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}