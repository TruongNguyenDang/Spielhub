using Spielhub.Entities.Identity;

namespace Spielhub.Entities.Rankings
{
    public class LeaderboardEntry
    {
        public long Id { get; private set; }
        public long LeaderboardId { get; private set; }
        public long UserProfileId { get; private set; }
        public decimal Score { get; private set; }
        public int? Rank { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }
        public virtual Leaderboard Leaderboard { get; private set; }
        public virtual UserProfile UserProfile { get; private set; }

        protected LeaderboardEntry() {}
        public LeaderboardEntry(long leaderboardId, long userProfileId)
        {
            LeaderboardId = leaderboardId;
            UserProfileId = userProfileId;
            Score = 0;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void UpdateScore(decimal score, int? rank)
        {
            Score += score;
            Rank = rank;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}