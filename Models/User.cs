using System.ComponentModel.DataAnnotations;

namespace technical_tests_backend_ssr.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? Password { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public bool Active { get; set; }

        // Relaciones
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}