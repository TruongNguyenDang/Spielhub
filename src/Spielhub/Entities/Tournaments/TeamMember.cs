using Spielhub.Entities.Identity;
using Spielhub.Enums;

namespace Spielhub.Entities.Tournaments
{
    public class TeamMember
    {
        public long TeamId { get; private set; }
        public long UserProfileId { get; private set; }
        public TeamMemberRole Role { get; private set; }
        public DateTimeOffset JoinedAt { get; private set; }

        // Navigation 1 chiều: TeamMember không giữ tham chiếu ngược về Team
        // (Team là bên Cha — Composition: Team ◆─ TeamMember)
        // TeamMember → UserProfile
        public virtual UserProfile UserProfile { get; private set; }

        protected TeamMember() { }

        public TeamMember(long teamId, long userProfileId, TeamMemberRole role = TeamMemberRole.Member)
        {
            TeamId = teamId;
            UserProfileId = userProfileId;
            Role = role;
            JoinedAt = DateTimeOffset.UtcNow;
        }

        public void PromoteToCaptain() => Role = TeamMemberRole.Captain;
        public void DemoteToMember() => Role = TeamMemberRole.Member;
    }
}
