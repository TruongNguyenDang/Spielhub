using System;

namespace Spielhub.Common
{
    public abstract class BaseEntity<TId>
    {
        public TId Id { get; protected set; }
        public DateTimeOffset CreateAt { get; protected set; }
        public string? CreateBy { get; protected set; }
        public DateTimeOffset UpdateAt { get; protected set; }
        public string? UpdateBy { get; protected set; }
        public bool IsDeleted { get; protected set; }

        protected BaseEntity()
        {
            CreateAt = DateTimeOffset.UtcNow;
            IsDeleted = false;
        }

        public void MarkAsDeleted(string deleteBy)
        {
            IsDeleted = true;
            UpdateAt = DateTimeOffset.UtcNow;
            UpdateBy = deleteBy;
        }
    }
}