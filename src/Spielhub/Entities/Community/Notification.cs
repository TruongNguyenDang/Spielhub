using Spielhub.Common;
using Spielhub.Entities.Identity;
using Spielhub.Enums;

namespace Spielhub.Entities.Community
{
    public class Notification : BaseEntity
    {
        public long UserId { get; private set; }
        public string Type { get; private set; }
        public string Title { get; private set; }
        public string Message { get; private set; }
        public NotificationStatus Status { get; private set; }
        public string? ReferenceType { get; private set; }
        public long? ReferenceId { get; private set; }
        public DateTimeOffset? ReadAt { get; private set; }
        public virtual User User {get; private set;}

        protected Notification() {}
        public Notification(long userId, string type, string title, string message, string? referenceType = null, long? referenceId = null) : base()
        {
            UserId = userId;
            Type = type;
            Title = title;
            Message = message;
            Status = NotificationStatus.Unread;
        }
        public void MarkAsRead()
        {
            Status = NotificationStatus.Read;
            ReadAt = DateTimeOffset.UtcNow;
        }
    }
}

