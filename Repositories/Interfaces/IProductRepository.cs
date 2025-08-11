using technical_tests_backend_ssr.Models;

namespace technical_tests_backend_ssr.Repositories.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> GetProductsWithLowStockAsync(int threshold);
    }
}