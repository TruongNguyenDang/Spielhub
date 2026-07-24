using Spielhub.Entities.Identity;

namespace Spielhub.Repositories.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetUserByUsernameOrEmailAsync(string identifier);
        Task<bool> ExistsByUsernameOrEmailAsync(string userName, string email);
    }
}

