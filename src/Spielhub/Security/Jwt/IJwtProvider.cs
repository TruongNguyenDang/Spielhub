using Spielhub.Entities.Identity;

namespace Spielhub.Security.Jwt
{
    public interface IJwtProvider
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
    }
}