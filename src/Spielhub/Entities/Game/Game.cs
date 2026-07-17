using System.Diagnostics.Eventing.Reader;
using Spielhub.Common;

namespace Spielhub.Entities.Game
{
    public class Game : BaseEntity
    {
        public string Name { get; private set; }
        public string Slug { get; private set; }
        public string Description { get; private set; }
        public bool IsActive { get; private set; }
        public string SecretApiKey { get; private set; }
        // Publisher id
        public long CreatedBy { get; private set; }

        public DateTimeOffset? DeletedAt { get; private set; }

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
            Name = isNameMissing ? Name : name.Trim();
            Description = isDescriptionMissing ? Description : desciption.Trim();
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

