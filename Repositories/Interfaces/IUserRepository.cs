using technical_tests_backend_ssr.Models;

namespace technical_tests_backend_ssr.Repositories.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetUserWithOrdersAsync(int id);
    }
}