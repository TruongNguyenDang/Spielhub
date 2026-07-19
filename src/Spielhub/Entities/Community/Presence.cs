
using Spielhub.Common;
using Spielhub.Enums;
using Spielhub.Entities.Games;

namespace Spielhub.Entities.Community
{
    public class Presence : BaseEntity
    {
        public long UserId { get; private set; }
        public PresenceStatus Status { get; private set; }
        public long? CurrentGameId { get; private set; }
        public DateTimeOffset? LastSeenAt { get; private set; }
        public virtual Game? CurrentGame { get; private set; }

        protected Presence() { }
        public Presence(long userId) : base()
        {
            UserId = userId;
            Status = PresenceStatus.Offline;
        }
        public void GoOnline()
        {
            Status = PresenceStatus.Online;
            CurrentGameId = null;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void JoinMatch(long matchId)
        {
            Status = PresenceStatus.InMatch;
            CurrentGameId = matchId;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void LeaveMatch()
        {
            Status = PresenceStatus.Online;
            CurrentGameId = null;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void GoOffline()
        {
            Status = PresenceStatus.Offline;
            CurrentGameId = null;
            LastSeenAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}

