using Spielhub.Common;

namespace Spielhub.Entities.Games
{
    public class Achievement : BaseEntity
    {
        public long GameId { get; private set; }
        // Unique in game
        public string AchievementKey { get; private set; }
        public string Name { get; private set; }
        public string? Description { get; private set; }
        // Những achievement muốn public các active thì định nghĩa thêm oẻ criteria còn descripton là dòng mô tả chung chung
        // 1 số achievement là ẩn tức ko biết rõ đk kích hoạt. Thường kết hợp cả 2 cách active bên dưới.
        public string? Criteria { get; private set; }
        public string? IconUrl { get; private set; }

        // achivement game có 2 chế độ kích hoạt
        /*
        1. Direct unlock: gọi trực tiếp để kích hoạt, vd như lên rank,...
        tartgetstatkey khác null thì là tên stat cần theo dõi, phải khớp với playerStatValue.StatKey 
        2. Progressive: tự động  active khi đạt đủ đk currentValue > threshold
        vd: "stat_matches_won" khi statkey này trong playerStateValue tích luỹ đủ thì mới kích hoạt.
        */
        public string? TargetStatKey { get; private set; }
        public int? ThresholdValue { get; private set; }
        public bool IsActive { get; private set; }
        public DateTimeOffset? DeletedAt { get; private set; }
        public virtual Game Game {get; private set; }

        protected Achievement() {}
        public Achievement(long gameId, string achievementKey, string name, string? description = null, 
            string? targetStatKey = null, string? criteria = null, string? iconUrl = null,
            int? thresholdValue = null) : base()
        {
            if (string.IsNullOrWhiteSpace(achievementKey)) throw new ArgumentException("AchievementKey is required.");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
            GameId = gameId;
            AchievementKey = achievementKey;
            Name = name;
            Description = description;
            TargetStatKey = targetStatKey;
            Criteria = criteria;
            IconUrl = iconUrl;
            ThresholdValue = thresholdValue;
            IsActive = false;
        }
        public void Activate() {
            IsActive = true;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            IsActive = false;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}