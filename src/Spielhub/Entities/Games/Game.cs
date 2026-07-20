using Spielhub.Common;
using Spielhub.Entities.Identity;

namespace Spielhub.Entities.Games
{
    public class Game : BaseEntity
    {
        public string Name { get; private set; }
        public string Slug { get; private set; }
        public string Description { get; private set; }
        public bool IsActive { get; private set; }
        public string SecretApiKey { get; private set; }

        // Publisher id (UserId — auth level)
        public long CreatedBy { get; private set; }

        public DateTimeOffset? DeletedAt { get; private set; }

        // Game → Publisher (User) — 1 chiều
        // Truy cập thông tin Publisher: game.Publisher!.Profile.DisplayName, .AvatarUrl, ...
        // Query "tất cả game của 1 publisher" vẫn dùng Where(g => g.CreatedBy == userId), navigation property không ảnh hưởng đến cách query.
        public virtual User? Publisher { get; private set; }

        protected Game() { }

        public Game(string name, string slug, string description, long createdBy, string secretApiKey) : base()
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
            if (string.IsNullOrWhiteSpace(slug)) throw new ArgumentException("Slug is required.");
            if (string.IsNullOrWhiteSpace(secretApiKey)) throw new ArgumentException("SecretApiKey is required.");
            if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required.");
            Name = name;
            Slug = slug;
            CreatedBy = createdBy;
            SecretApiKey = secretApiKey;
            Description = description;
            IsActive = true;
        }

        public void UpDateInfor(string? name, string? desciption)
        {
            bool isNameMissing = string.IsNullOrEmpty(name?.Trim());
            bool isDescriptionMissing = string.IsNullOrEmpty(desciption?.Trim());
            if (isNameMissing && isDescriptionMissing)
            {
                throw new ArgumentException("Change Name or Description.");
            }
            // Thêm dấu ! vì nếu isNameMissing là false, name chắc chắn không null
            Name = isNameMissing ? Name : name!.Trim();
            Description = isDescriptionMissing ? Description : desciption!.Trim();
        }
        public void DeActive()
        {
            IsActive = false;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void Active()
        {
            IsActive = true;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}

