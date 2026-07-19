using Spielhub.Common;
using Spielhub.Entities.Identity;

namespace Spielhub.Entities.Games
{
    public class PlayerStatValue : BaseEntity
    {
        public long UserProfileId { get; private set; }
        public long GameId { get; private set; }
        // Phải khớp với Achievement.TargetStatKey để trigger auto unlock
        public string StatKey { get; private set; }
        public int CurrentValue { get; private set; }
        public virtual UserProfile UserProfile {get; private set;}
        public virtual Game Game {get; private set;}

        protected PlayerStatValue() { }
        public PlayerStatValue(long userProfileId, long gameId, string statKey)
        {
            if (string.IsNullOrWhiteSpace(statKey)) throw new ArgumentException("StatKey is required.");
            UserProfileId = userProfileId;
            GameId = gameId;
            StatKey = statKey;
            CurrentValue = 0;
        }
        public void Increment(int amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be possition.");
            CurrentValue += amount;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}