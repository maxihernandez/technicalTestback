using technical_tests_backend_ssr.Models;

namespace technical_tests_backend_ssr.Repositories.Interfaces
{
    public interface IOrderDetailRepository : IGenericRepository<OrderDetail>
    {
        Task<IEnumerable<OrderDetail>> GetByOrderIdAsync(int orderId);
        Task<IEnumerable<OrderDetail>> GetByProductIdAsync(int productId);
    }
}