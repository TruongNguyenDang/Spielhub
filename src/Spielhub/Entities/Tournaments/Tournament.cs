using Spielhub.Common;
using Spielhub.Entities.Games;
using Spielhub.Entities.Identity;
using Spielhub.Enums;

namespace Spielhub.Entities.Tournaments
{
    public class Tournament : BaseEntity
    {
        public long GameId {get; private set;}
        public string Name {get; private set;}
        public string? Description {get; private set;}
        public TournamentStatus Status {get; private set;}
        public TournamentFormat Format {get; private set;}
        public int? MaxTeam {get; private set;}
        public int? MaxPlayer {get; private set;}
        public DateTimeOffset? StartAt {get; private set;}
        public DateTimeOffset? EndAt {get; private set;}
        public long CreateBy {get; private set;}
        public DateTimeOffset? DeletedAt {get; private set;}
        public virtual Game Game {get; private set;}
        public virtual User CreatedByUser {get; private set;}

        protected Tournament() {}
        public Tournament(long gameId, string name, TournamentFormat format, long createBy, string? description = null,
            int? maxTeam = null, int? maxPlayer = null, DateTimeOffset? startAt = null, DateTimeOffset? endAt = null) : base()
        {
            if(string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
            GameId = gameId;
            Name = name;
            Format = format;
            Status = TournamentStatus.Draft;
            CreateBy = createBy;
            Description = description;
            MaxPlayer = maxPlayer;
            MaxTeam = maxTeam;
            StartAt = startAt;
            EndAt = endAt;
        }
        public void ChangeStatus(TournamentStatus status)
        {
            Status = status;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}

