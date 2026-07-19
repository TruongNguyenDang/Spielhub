using Spielhub.Enums;

namespace Spielhub.Entities.Tournaments
{
    public class TeamMember
    {
        public long TeamId { get; private set; }
        public long UserProfileId { get; private set; }
        public TeamMemberRole Role { get; private set; }
        public DateTimeOffset JoinedAt { get; private set; }
        public virtual Team Team {get; private set;}
        
        protected TeamMember() {}
        public TeamMember(long teamId, long userProfileId, TeamMemberRole role = TeamMemberRole.Member) : base()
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

