using System;

namespace Spielhub.Common
{
    public abstract class BaseEntity
    {
        public long Id { get; protected set; }
        public DateTimeOffset CreatedAt { get; protected set; }
        public DateTimeOffset? UpdatedAt { get; protected set; }

        protected BaseEntity()
        {
            CreatedAt = DateTimeOffset.UtcNow;
        }
    }
}