using Spielhub.Entities.Identity;

namespace Spielhub.Repositories.Interfaces
{
    public interface ITokenRepository : IGenericRepository<Token>
    {
        Task<Token?> GetRefreshTokenAsync(string refreshToken);
        Task RevokeAllTokensForUserAsync(long userId);
    }
}