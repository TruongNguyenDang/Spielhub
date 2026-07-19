using Spielhub.Common;
using Spielhub.Entities.Games;
using Spielhub.Entities.Tournaments;
using Spielhub.Enums;

namespace Spielhub.Entities.Matches
{
    public class Match : BaseEntity
    {
        public long GameId {get; private set;}
        public long? TournamentId {get; private set;}
        public MatchStatus Status {get; private set;}
        public MatchMode Mode {get; private set;}
        public DateTimeOffset? StartedAt {get; private set;}
        public DateTimeOffset? EndedAt {get; private set;}
        public long CreatedBy {get; private set;}
        public virtual ICollection<MatchParticipant> Participants {get; private set;}
        public virtual Game Game {get; private set;}
        public virtual Tournament? Tournament {get; private set;}

        protected Match()
        {
            Participants = new HashSet<MatchParticipant>();
        }
        public Match(long gameId, MatchMode mode, long createdBy, long? tournamentId = null) : base()
        {
            GameId       = gameId;
            Mode         = mode;
            CreatedBy    = createdBy;
            TournamentId = tournamentId;
            Status       = MatchStatus.Draft;
            Participants = new HashSet<MatchParticipant>();
        }
        public void Start()
        {
            Status    = MatchStatus.InProgress;
            StartedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void Complete()
        {
            Status    = MatchStatus.Completed;
            EndedAt   = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void Cancel()
        {
            Status    = MatchStatus.Cancelled;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}