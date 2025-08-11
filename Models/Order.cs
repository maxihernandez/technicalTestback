using System.ComponentModel.DataAnnotations;

namespace technical_tests_backend_ssr.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        public DateTime OrderDate { get; set; }
        
        [MaxLength(200)]
        public string? ShippingAddress { get; set; }
        
        public decimal TotalAmount { get; set; }
        
        public OrderStatus Status { get; set; }
        
        // Relaciones
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;
        
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
    
    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }
}