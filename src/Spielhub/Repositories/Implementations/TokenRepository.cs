using Microsoft.EntityFrameworkCore;
using Spielhub.Data;
using Spielhub.Entities.Identity;
using Spielhub.Repositories.Interfaces;

namespace Spielhub.Repositories.Implementations
{
    public class TokenRepository : GenericRepository<Token>, ITokenRepository
    {
        public TokenRepository(AppDbContext context) : base(context){ }

        public async Task<Token?> GetRefreshTokenAsync(string refreshToken)
        {
            return await DbSet.FirstOrDefaultAsync(t => t.RefreshToken == refreshToken);
        }
        public async Task RevokeAllTokensForUserAsync(long userId)
        {
            // Tim tat ca token dang hoat dong cua user (chua bi revoke va chua bi het han)
            var activeTokens  = await DbSet
                .Where(t => t.UserId == userId && t.RevokedAt == null && t.RefreshExpireAt > DateTimeOffset.UtcNow)
                .ToArrayAsync();
            foreach (var token in activeTokens)
            {
                token.Revoke();
            }
            DbSet.UpdateRange(activeTokens);
        }
    }
}

