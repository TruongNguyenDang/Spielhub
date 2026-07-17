using Spielhub.Common;

namespace Spielhub.Entities.Game
{
    public class Achievement : BaseEntity
    {
        public long GameId { get; private set; }
        // Unique in game
        public string AchievementKey { get; private set; }
        public string Name { get; private set; }
        public string? Description { get; private set; }
        public string? Criteria { get; private set; }
        public string? IconUrl { get; private set; }
        public string? TargetStatKey { get; private set; }
        public int? ThresholdValue { get; private set; }
        public bool IsActive { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }

        protected Achievement() {}
        public Achievement(long gameId, string achievementKey, string name, string? description = null, 
            string? targetStatKey = null, string? criteria = null, string? iconUrl = null,
            int? thresholdValue = null) : base()
        {
            if (string.IsNullOrWhiteSpace(achievementKey)) throw new ArgumentException("AchievementKey is required.");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
            GameId = gameId;
            AchievementKey = achievementKey;
            Name = name;
            Description = description;
            TargetStatKey = targetStatKey;
            Criteria = criteria;
            IconUrl = iconUrl;
            ThresholdValue = thresholdValue;
            IsActive = false;
        }
        public void Activate() => IsActive = true;

        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            IsActive = false;
        }
    }
}