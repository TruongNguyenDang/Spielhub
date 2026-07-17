
using Spielhub.Common;


namespace Spielhub.Entities.Identity
{
    public class Tokens : BaseEntity
    {
        public long UserId { get; private set; }
        public string RefreshToken { get; private set; }
        public DateTimeOffset RefreshExpireAt { get; private set; }
        public DateTimeOffset? RevokedAt { get; private set; }
        public string? DeviceInfo { get; private set; }


        protected Tokens() { }

        public Tokens(long userId, string refreshToken, DateTimeOffset refreshExpireAt, string? deviceInfo = null) : base()
        {
            if (string.IsNullOrWhiteSpace(refreshToken)) throw new ArgumentException("RefreshToken is required");
            UserId = userId;
            RefreshToken = refreshToken;
            RefreshExpireAt = refreshExpireAt;
            DeviceInfo = deviceInfo;
        }

        public void Revoke()
        {
            RevokedAt = DateTimeOffset.UtcNow;
        }
        public bool IsActive() => RevokedAt is null && RefreshExpireAt > DateTimeOffset.UtcNow;
    }
}
