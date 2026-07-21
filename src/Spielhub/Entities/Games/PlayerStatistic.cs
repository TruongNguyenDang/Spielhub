using Spielhub.Entities.Identity;

namespace Spielhub.Entities.Games
{
    public class PlayerStatic
    {
        public long Id {get; private set;}
        public long UserProfileId {get; private set;}
        public long GameId {get; private set;}
        public int TotalMatches {get; private set;}
        public int TotalWins {get; private set;}
        public int TotalLosses {get; private set;}
        public int TotalDraws {get; private set;}
        public decimal TotalScore {get; private set;}
        public int PlayTimeMinutes {get; private set;}
        public DateTimeOffset UpdatedAt {get; private set;}
        public virtual UserProfile UserProfile {get; private set;}
        public virtual Game Game {get; private set;}

        protected PlayerStatic() {}
        public PlayerStatic(long userProfileId, long gameId)
        {
            UserProfileId = userProfileId;
            GameId = gameId;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void ApplyMatchResult(bool isWin, bool isDraw, decimal score, int playTimeMinutes)
        {
            TotalMatches += 1;
            TotalScore += score;
            PlayTimeMinutes += playTimeMinutes;
            if(isDraw) TotalDraws += 1;
            else if(isWin) TotalWins += 1;
            else TotalLosses += 1;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}