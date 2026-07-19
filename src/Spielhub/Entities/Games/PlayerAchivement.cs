namespace Spielhub.Entities.Games
{
    public class PlayerAchievement
    {
        public long UserProfileId { get; private set; }
        public long AchievementId { get; private set; }
        public DateTimeOffset UnlockedAt { get; private set; }

        protected PlayerAchievement() {}
        public PlayerAchievement(long userProfileId, long achievementId)
        {
            UserProfileId = userProfileId;
            AchievementId = achievementId;
            UnlockedAt = DateTimeOffset.UtcNow;
        }
    }
} 

