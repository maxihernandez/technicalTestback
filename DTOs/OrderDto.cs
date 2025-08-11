namespace technical_tests_backend_ssr.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string? ShippingAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public List<OrderDetailDto>? OrderDetails { get; set; }
    }

    public class CreateOrderDto
    {
        public string? ShippingAddress { get; set; }
        public int UserId { get; set; }
        public List<CreateOrderDetailDto> OrderDetails { get; set; } = new List<CreateOrderDetailDto>();
    }

    public class UpdateOrderDto
    {
        public string? ShippingAddress { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}