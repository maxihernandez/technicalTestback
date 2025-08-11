using technical_tests_backend_ssr.DTOs;

namespace technical_tests_backend_ssr.Services.Interfaces
{
    public interface IOrderDetailService
    {
        Task<IEnumerable<OrderDetailDto>> GetAllOrderDetailsAsync();
        Task<OrderDetailDto?> GetOrderDetailByIdAsync(int id);
        Task<IEnumerable<OrderDetailDto>> GetOrderDetailsByOrderIdAsync(int orderId);
        Task<IEnumerable<OrderDetailDto>> GetOrderDetailsByProductIdAsync(int productId);
        Task<OrderDetailDto> AddOrderDetailAsync(int orderId, CreateOrderDetailDto orderDetailDto);
        Task UpdateOrderDetailAsync(int id, UpdateOrderDetailDto orderDetailDto);
        Task DeleteOrderDetailAsync(int id);
    }
}