using JWTWebApi.Models;

namespace JWTWebApi.Data.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
        Task<User> GetUserWithOrdersAsync(int userId);
        Task<bool> EmailExistsAsync(string email);
        Task<IEnumerable<User>> GetUsersByStatusAsync(bool isActive);
    }
}
