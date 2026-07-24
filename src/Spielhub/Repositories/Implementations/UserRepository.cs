using Microsoft.EntityFrameworkCore;
using Spielhub.Data;
using Spielhub.Entities.Identity;
using Spielhub.Repositories.Interfaces;

namespace Spielhub.Repositories.Implementations
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context){ }

        public async Task<bool> ExistsByUsernameOrEmailAsync(string userName, string email)
        {
            return await DbSet.AnyAsync(u => u.Username == userName || u.Email == email);
        }

        public async Task<User?> GetUserByUsernameOrEmailAsync(string identifier)
        {
            return await DbSet.FirstOrDefaultAsync(u => u.Username == identifier || u.Email == identifier);
        }
    }
}

