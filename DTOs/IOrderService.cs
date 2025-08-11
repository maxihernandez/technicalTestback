using technical_tests_backend_ssr.DTOs;

namespace technical_tests_backend_ssr.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
        Task<OrderDto?> GetOrderByIdAsync(int id);
        Task<OrderDto?> GetOrderWithDetailsAsync(int id);
        Task<OrderDto> CreateOrderAsync(CreateOrderDto orderDto);
        Task UpdateOrderAsync(int id, UpdateOrderDto orderDto);
        Task DeleteOrderAsync(int id);
        Task<IEnumerable<OrderDto>> GetOrdersByUserAsync(int userId);
        Task<IEnumerable<OrderDto>> GetOrdersByStatusAsync(string status);
    }
}