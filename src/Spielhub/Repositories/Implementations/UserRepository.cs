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

        public Task<User?> GetUserByUsernameOrEmailAsync(string identifier)
        {
            throw new NotImplementedException();
        }
    }
}

