
using Spielhub.Entities.Identity;
using Spielhub.Enums;

namespace Spielhub.Entities.Community
{
    public class Follow
    {
        public long FollowerId { get; private set; }
        public long FollowingId { get; private set; }
        public FollowStatus Status { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public virtual UserProfile Follower { get; private set; }
        public virtual UserProfile Following { get; private set; }


        protected Follow() { }
        public Follow(long followerId, long followingId)
        {
            FollowerId = followerId;
            FollowingId = followingId;
            Status = FollowStatus.Following;
            CreatedAt = DateTimeOffset.UtcNow;
        }
        public void Block()
        {
            Status = FollowStatus.Blocked;
        }
    }
}

