using JWTWebApi.Models;
using JWTWebApi.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using JWTWebApi.Data.Database;

namespace JWTWebApi.Data.Repositories.Dao
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbContext.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == email);
            return user ?? throw new KeyNotFoundException($"User with email {email} not found");
        }

        public async Task<IEnumerable<User>> GetUsersByStatusAsync(bool isActive)
        {
            return await _dbContext.Users
                .Where(u => u.IsActive == isActive)
                .ToListAsync();
        }

        public async Task<User> GetUserWithOrdersAsync(int userId)
        {
            var user = await _dbContext.Users
                .Include(u => u.Orders)
                .ThenInclude(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(u => u.Id == userId);

            return user ?? throw new KeyNotFoundException($"User with ID {userId} not found");
        }
    }
}
