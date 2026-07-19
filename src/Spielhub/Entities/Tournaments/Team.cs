using Spielhub.Common;
using Spielhub.Entities.Games;

namespace Spielhub.Entities.Tournaments
{
    public class Team : BaseEntity
    {
        public long GameId { get; private set; }
        public string Name { get; private set; }
        // Tên viết tắt hay hiển thị trong bảng/tổ đấu gọi là tag
        public string? Tag { get; private set; }
        public string? Description { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }
        public virtual ICollection<TeamMember> Members { get; private set; }
        public virtual Game Game {get; private set;}

        protected Team()
        {
            Members = new HashSet<TeamMember>();
        }
        public Team(long gameId, string name, string? tag = null, string? description = null) : base()
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
            GameId = gameId;
            Name = name;
            Tag = tag;
            Description = description;
            Members = new HashSet<TeamMember>();
        }
        public void UpdateInfor(string name, string? tag, string? description)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
            Name = name;
            Tag = tag;
            Description = description;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}