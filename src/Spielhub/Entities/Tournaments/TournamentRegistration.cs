using Spielhub.Common;
using Spielhub.Entities.Identity;
using Spielhub.Enums;

namespace Spielhub.Entities.Tournaments
{
    public class TournamnentRegistration : BaseEntity
    {
        public long TournamentId {get; private set; }
        public long TeamId {get; private set; }
        public RegistrationStatus Status {get; private set; }
        public long? ReviewedBy {get; private set; }
        public DateTimeOffset? ReviewedAt {get; private set; }
        public virtual Tournament Tournament {get; private set;}
        public virtual Team Team {get; private set;}
        public virtual User? ReviewedByUser {get; private set;}

        protected TournamnentRegistration(){}
        public TournamnentRegistration(long tournamentId, long teamId) : base()
        {
            TournamentId = tournamentId;
            TeamId = teamId;
            Status = RegistrationStatus.Pending;
        }
        public void Approve(long reviewedId)
        {
            Status = RegistrationStatus.Approved;
            ReviewedBy = reviewedId;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}

