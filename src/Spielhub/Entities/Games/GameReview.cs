using Spielhub.Common;
using Spielhub.Entities.Identity;

namespace Spielhub.Entities.Games
{
    public class GameReview : BaseEntity
    {
        public long UserProfileId { get; private set; }
        public long GameId { get; private set; }
        public int Rating { get; private set; }
        public string? Comment { get; private set; }
        public virtual Game Game { get; private set; }
        public virtual UserProfile UserProfile { get; private set; }

        protected GameReview() { }
        public GameReview(long userProfileId, long gameId, int rating, string? comment = null)
        {
            if (rating < 1 || rating > 5) throw new ArgumentException(nameof(rating), "rating must be in 1-5");
            GameId = gameId;
            UserProfileId = userProfileId;
            Rating = rating;
            Comment = comment;
        }
        public void UpdateReview(int rating, string? comment)
        {
            if (rating < 1 || rating > 5) throw new ArgumentException(nameof(rating), "rating must be in 1-5");
            Rating = rating;
            Comment = comment;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}

