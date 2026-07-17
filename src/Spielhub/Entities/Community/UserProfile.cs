

using Spielhub.Common;


namespace Spielhub.Entities.Identity
{
    public class UserProfile : BaseEntity
    {
        public long UserId { get; private set; }
        public string? AvatarUrl { get; private set; }
        public string? BannerUrl { get; private set; }
        public string? Bio { get; private set; }
        public string? Location { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }
        public virtual User User { get; private set; }

        protected UserProfile() { }
        public UserProfile(long userId) : base()
        {
            UserId = userId;
        }
        public void UpdateProfile(string? avatarUrl, string? bannerUrl, string? bio, string? location)
        {
            AvatarUrl = avatarUrl;
            BannerUrl = bannerUrl;
            Bio = bio;
            Location = location;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void SOftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
        }
    }
}