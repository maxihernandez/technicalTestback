using technical_tests_backend_ssr.Models;

namespace technical_tests_backend_ssr.Repositories.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<Category?> GetCategoryWithProductsAsync(int id);
    }
}