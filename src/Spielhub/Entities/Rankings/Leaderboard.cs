using Spielhub.Common;
using Spielhub.Entities.Games;
using Spielhub.Entities.Tournaments;
using Spielhub.Enums;

namespace Spielhub.Entities.Rankings
{
    public class Leaderboard : BaseEntity
    {
        public long? GameId { get; private set; }
        public long? TournamentId { get; private set; }
        public LeaderboardScope Scope { get; private set; }
        public string Name { get; private set; }
        public string? Description { get; private set; }
        public bool IsActive { get; private set; }
        public virtual Game? Game { get; private set; }
        public virtual Tournament? Tournament { get; private set; }

        protected Leaderboard(){} 
        public Leaderboard(string name, LeaderboardScope scope, bool isActive, long? gameId = null, long? tournamentId = null, string? description = null) :base()
        {
            Name = name;
            Scope = scope;
            IsActive = isActive;
            GameId = gameId;
            TournamentId = tournamentId;
            Description = description;
        }
    }
}