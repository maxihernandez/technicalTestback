namespace technical_tests_backend_ssr.Models
{
    public class OrderDetail
    {
        public int Id { get; set; }
        
        public int Quantity { get; set; }
        
        public decimal UnitPrice { get; set; }
        
        // Relaciones
        public int OrderId { get; set; }
        public virtual Order Order { get; set; } = null!;
        
        public int ProductId { get; set; }
        public virtual Product Product { get; set; } = null!;
    }
}