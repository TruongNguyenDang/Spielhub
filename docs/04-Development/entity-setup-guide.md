# Hướng dẫn khởi tạo Entities — Spielhub

> Dựa trực tiếp trên `Spielhub.dbml` (ERD v2.0).  
> Bạn tự tạo folder, gõ code theo file này, và ngẫm lại quan hệ qua từng class.

---

## Cấu trúc Folder gợi ý

```
src/Spielhub/
├── Common/
│   └── BaseEntity.cs          ← đã tạo
├── Enums/
│   ├── UserRole.cs            ← đã tạo
│   ├── UserStatus.cs          ← đã tạo
│   ├── FollowStatus.cs
│   ├── PresenceStatus.cs
│   ├── MatchStatus.cs
│   ├── MatchMode.cs
│   ├── TournamentStatus.cs
│   ├── TournamentFormat.cs
│   ├── RegistrationStatus.cs
│   ├── NotificationStatus.cs
│   └── LeaderboardScope.cs
├── Entities/
│   ├── Identity/
│   │   ├── User.cs
│   │   └── Token.cs
│   ├── Community/
│   │   ├── UserProfile.cs
│   │   ├── Follow.cs
│   │   ├── Presence.cs
│   │   └── Notification.cs
│   ├── Game/
│   │   ├── Game.cs
│   │   ├── GameReview.cs
│   │   ├── Achievement.cs
│   │   ├── PlayerAchievement.cs
│   │   ├── PlayerStatValue.cs
│   │   └── PlayerStatistic.cs
│   ├── Tournament/
│   │   ├── Tournament.cs
│   │   ├── Team.cs
│   │   ├── TeamMember.cs
│   │   └── TournamentRegistration.cs
│   ├── Match/
│   │   ├── Match.cs
│   │   └── MatchParticipant.cs
│   └── Ranking/
│       ├── Leaderboard.cs
│       └── LeaderboardEntry.cs
├── Controllers/
│   ├── Identity/       ← AuthController.cs, UsersController.cs
│   ├── Community/      ← ProfilesController.cs, FollowsController.cs
│   ├── Game/           ← GamesController.cs, AchievementsController.cs
│   ├── Match/          ← MatchesController.cs
│   ├── Tournament/     ← TournamentsController.cs, TeamsController.cs
│   └── Ranking/        ← LeaderboardsController.cs
├── Services/
│   ├── Interfaces/     ← IAuthService.cs, IGameService.cs, ...
│   └── Implementations/← AuthService.cs, GameService.cs, ...
├── Repositories/
│   ├── Interfaces/
│   └── Implementations/
├── DTOs/
│   ├── Identity/
│   ├── Community/
│   ├── Game/
│   ├── Match/
│   ├── Tournament/
│   └── Ranking/
└── Data/
    ├── Configurations/ ← UserConfiguration.cs, GameConfiguration.cs, ...
    └── AppDbContext.cs
```

> **Lưu ý Controller vs Domain:** Controller không cần đặt tên theo từng Entity.
> Ví dụ: `TeamsController` phục vụ cả `Team` lẫn `TeamMember`. 
> `GamesController` phục vụ `Game`, còn `AchievementsController` tách riêng vì luồng nghiệp vụ khác biệt.

---

## Kiến thức nền trước khi gõ code

### A. `private set` vs `protected set` vs không set

| Khai báo | Ai được ghi? | Khi nào dùng? |
|---|---|---|
| `public get; private set;` | Chỉ bên trong class hiện tại | Thuộc tính thay đổi qua Method nội bộ |
| `public get; protected set;` | Class này + class kế thừa | Thuộc tính BaseEntity (Id, CreatedAt...) |
| `public get; init;` | Chỉ lúc khởi tạo (constructor) | Khóa ngoại thuần không thay đổi sau khi tạo |

---

### B. Quy tắc Navigation Property

#### Quan hệ 1-N (Cha → nhiều Con): ICollection với HashSet

```
// Phía Cha (1): virtual ICollection, khởi tạo bằng new HashSet<>()
public virtual ICollection<Token> Tokens { get; private set; } = new HashSet<Token>();

// Phía Con (N): BẮT BUỘC có cả FK (long) VÀ virtual navigation object
public long UserId { get; private set; }           // FK — dùng để INSERT nhanh không cần SELECT cha
public virtual User User { get; private set; }      // Navigation — dùng khi cần Include() để load dữ liệu
```

**Tại sao `ICollection` thay vì `List`?**
EF Core Lazy Loading dùng proxy class bọc bên ngoài lúc runtime. Nếu dùng `List<T>` (concrete), proxy không hoạt động.
`ICollection<T>` là interface → proxy có thể implement và intercept lời gọi để load data.

**Tại sao `HashSet` thay vì `List`?**
- HashSet tự loại bỏ trùng lặp — phù hợp với bản chất dữ liệu DB
- Hiệu năng tìm kiếm O(1) thay vì O(n) của List

**⚠️ Phân biệt rõ: dùng cái gì ở tầng nào**

| Nơi dùng | Kiểu dùng | Lý do |
|---|---|---|
| **Khai báo thuộc tính** (Entity) | `ICollection<T>` | Interface → EF Proxy hoạt động, linh hoạt |
| **Khởi tạo trong Constructor** (Entity) | `new HashSet<T>()` | Tránh null, loại trùng lặp, phù hợp dữ liệu DB |
| **Ở tầng Service** khi thao tác | `List<T>` | Dễ thao tác: thêm, xóa, duyệt index, LINQ đầy đủ |

```csharp
// ✅ ĐÚNG — Entity khai báo ICollection, khởi tạo HashSet
public virtual ICollection<Token> Tokens { get; private set; } = new HashSet<Token>();

// ✅ ĐÚNG — Service nhận/trả về List<T> để thao tác
public List<Token> GetActiveTokens(User user)
{
    return user.Tokens.Where(t => t.IsActive()).ToList(); // .ToList() chuyển sang List
}
```

#### Quan hệ 1-1 (ví dụ User → UserProfile):

```
// Phía Principal (User): chứa 1 object trực tiếp, không dùng Collection
public virtual UserProfile? Profile { get; private set; }

// Phía Dependent (UserProfile): BẮT BUỘC có FK + virtual navigation ngược
public long UserId { get; private set; }           // FK
public virtual User User { get; private set; }      // Navigation ngược về User
```

#### Tóm tắt quy tắc:

| Quan hệ | Phía Cha/Principal | Phía Con/Dependent |
|---|---|---|
| 1-N | `virtual ICollection<Con>` + `new HashSet<>()` | `long ParentId` + `virtual Parent Parent` |
| 1-1 | `virtual Con? Con` | `long PrincipalId` + `virtual Principal Principal` |
| Navigation 1 chiều | Chỉ đặt ở phía hay query từ đó | Không đặt chiều ngược lại |

---

### C. Chính sách: KHÔNG dùng Data Annotations trong Entity

**Data Annotations** như `[Required]`, `[MaxLength]`, `[ForeignKey]`, `[InverseProperty]` là các attribute từ
`System.ComponentModel.DataAnnotations` và `Microsoft.EntityFrameworkCore`.

**Vấn đề khi dùng trong Entity:**
- Entity file bị phụ thuộc chặt vào thư viện EF Core → vi phạm nguyên tắc tách biệt tầng
- Logic cấu hình DB bị rải rác khắp nơi, khó maintain
- Entity trở nên "rối" — vừa là class nghiệp vụ vừa là config DB

**Thay thế bằng Fluent API tách file:**
```csharp
// Data/Configurations/UserConfiguration.cs
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(255);
        builder.HasIndex(x => x.Email).IsUnique();
        // Quan hệ, cascade, check constraint... đều ở đây
    }
}

// AppDbContext.cs — CHỈ 1 dòng duy nhất trong OnModelCreating
modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
// EF Core tự quét tất cả file IEntityTypeConfiguration<T> trong project
```

Kết quả: Entity file **thuần C#**, không một dòng EF Core nào. Cấu hình DB tập trung ở `Data/Configurations/`.

---

### D. Cascade Delete theo thiết kế DBML

| Quan hệ | Rule DBML | EF Core |
|---|---|---|
| `tokens → users` | `delete: cascade` | `DeleteBehavior.Cascade` |
| `user_profiles → users` | `delete: restrict` | `DeleteBehavior.Restrict` |
| `follows → player_profiles` | `delete: cascade` | `DeleteBehavior.Cascade` |
| `presences → users` | `delete: cascade` | `DeleteBehavior.Cascade` |
| `notifications → users` | `delete: cascade` | `DeleteBehavior.Cascade` |
| `games.created_by → users` | `delete: restrict` | `DeleteBehavior.Restrict` |
| `match_participants → matches` | `delete: cascade` | `DeleteBehavior.Cascade` |
| `matches.tournament_id → tournaments` | `delete: set null` | `DeleteBehavior.SetNull` |
| `tournaments.created_by → users` | `delete: restrict` | `DeleteBehavior.Restrict` |
| `leaderboard_entries → player_profiles` | `delete: cascade` | `DeleteBehavior.Cascade` |
| `player_statistics → player_profiles` | `delete: cascade` | `DeleteBehavior.Cascade` |

**Quy tắc nhớ nhanh:**
- **Cascade**: Con không có nghĩa gì nếu không có Cha (CartItem mất nếu Cart mất)
- **Restrict**: Con vẫn cần tồn tại dù Cha bị xóa (Game đã tạo Match thì không xóa Game được)
- **SetNull**: Quan hệ tùy chọn — Con vẫn sống, chỉ mất liên kết (Match casual mất Tournament thì vẫn là Match)

---

### E. Về `deleted_at` (Soft Delete)

DBML dùng `deleted_at` (DateTime nullable). Chọn cách này thay vì `bool IsDeleted` vì:
- Biết chính xác **khi nào** bị xóa (audit trail)
- Dễ query: `WHERE deleted_at IS NULL` = đang active
- Filter bằng Global Query Filter của EF Core: `builder.HasQueryFilter(x => x.DeletedAt == null)`

**Chọn:** Dùng `DateTimeOffset? DeletedAt` theo đúng DBML.

Một số bảng **không có** Soft Delete (hard delete): `tokens`, `follows`, `presences`, `player_statistics`, `leaderboard_entries`. Các bảng này **không kế thừa** BaseEntity đầy đủ — ta sẽ xử lý bằng cách **không có field `DeletedAt`** trong BaseEntity
(BaseEntity chỉ chứa Id + CreatedAt + UpdatedAt) còn `DeletedAt` sẽ được thêm tay vào từng Entity cần.

---

## Toàn bộ Enums (Tự tạo các file này trong `Enums/`)

```csharp
// FollowStatus.cs
namespace Spielhub.Enums
{
    public enum FollowStatus { Following, Blocked }
}

// PresenceStatus.cs
namespace Spielhub.Enums
{
    public enum PresenceStatus { Online, Offline, InMatch, Away }
}

// MatchStatus.cs
namespace Spielhub.Enums
{
    public enum MatchStatus { Draft, Scheduled, InProgress, Completed, Cancelled }
}

// MatchMode.cs
namespace Spielhub.Enums
{
    public enum MatchMode { Solo, OneVsOne, Team }
}

// TournamentStatus.cs
namespace Spielhub.Enums
{
    public enum TournamentStatus { Draft, RegistrationOpen, Ongoing, Completed, Cancelled }
}

// TournamentFormat.cs
namespace Spielhub.Enums
{
    public enum TournamentFormat { SingleElimination, DoubleElimination, RoundRobin, Swiss }
}

// RegistrationStatus.cs
namespace Spielhub.Enums
{
    public enum RegistrationStatus { Pending, Approved, Rejected, Withdrawn }
}

// NotificationStatus.cs
namespace Spielhub.Enums
{
    public enum NotificationStatus { Unread, Read, Archived }
}

// LeaderboardScope.cs
namespace Spielhub.Enums
{
    public enum LeaderboardScope { Global, Game, Tournament, Season }
}
```

---

## Cập nhật BaseEntity

> Quyết định: BaseEntity chỉ giữ `Id + CreatedAt + UpdatedAt`.  
> `DeletedAt` thêm thủ công vào từng Entity cần. Không generic nữa vì **toàn project dùng `bigint` (long)**.

```csharp
// Common/BaseEntity.cs
using System;

namespace Spielhub.Common
{
    public abstract class BaseEntity
    {
        // PK: bigint trong PostgreSQL → long trong C#
        public long Id { get; protected set; }

        // timestamptz → DateTimeOffset (có timezone offset)
        public DateTimeOffset CreatedAt { get; protected set; }

        // nullable vì DBML không đánh [not null] cho updated_at
        public DateTimeOffset? UpdatedAt { get; protected set; }

        protected BaseEntity()
        {
            CreatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

## Domain: Identity

### 📄 User.cs — `Entities/Identity/User.cs`

```csharp
using System;
using System.Collections.Generic;
using Spielhub.Common;
using Spielhub.Enums;

namespace Spielhub.Entities.Identity
{
    public class User : BaseEntity
    {
        // === PROPERTIES (theo đúng cột trong DBML) ===

        // varchar(255) not null unique — cấu hình unique index ở Configuration
        public string Email { get; private set; }

        // varchar(50) not null unique
        public string Username { get; private set; }

        // varchar(255) not null — không bao giờ lộ ra ngoài
        public string PasswordHash { get; private set; }

        // varchar(100) not null
        public string DisplayName { get; private set; }

        // Enum user_role not null default 'player'
        public UserRole Role { get; private set; }

        // Enum user_status not null default 'active'
        public UserStatus Status { get; private set; }

        // timestamptz nullable (soft delete) — null = đang hoạt động
        public DateTimeOffset? DeletedAt { get; private set; }

        // === NAVIGATION PROPERTIES (1 chiều: User → con) ===

        // Quan hệ 1-N: User 1 → n Token
        // Composition: Token mất nếu User bị xóa (Cascade)
        // Dùng virtual để EF Core Lazy Loading proxy hoạt động
        // Dùng ICollection (interface) — KHÔNG dùng List (concrete)
        // Khởi tạo bằng HashSet để tránh trùng lặp và NullReferenceException
        public virtual ICollection<Token> Tokens { get; private set; }

        // Quan hệ 1-1: User 1 → 1 UserProfile
        // Dùng object trực tiếp (không phải Collection) vì chỉ có 1
        // nullable vì Admin không có Profile
        public virtual UserProfile? Profile { get; private set; }

        // === EF Core Constructor (bắt buộc có, protected để không ai gọi từ ngoài) ===
        protected User()
        {
            Tokens = new HashSet<Token>();  // HashSet, không phải List
        }

        // === Business Constructor ===
        // Chỉ nhận những gì bắt buộc theo DBML [not null]
        public User(string email, string username, string passwordHash, string displayName,
                    UserRole role = UserRole.Player) : base()
        {
            // Guard Clause: bảo vệ tính toàn vẹn ngay tại constructor
            if (string.IsNullOrWhiteSpace(email))        throw new ArgumentException("Email is required.");
            if (string.IsNullOrWhiteSpace(username))     throw new ArgumentException("Username is required.");
            if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("PasswordHash is required.");
            if (string.IsNullOrWhiteSpace(displayName))  throw new ArgumentException("DisplayName is required.");

            Email        = email;
            Username     = username;
            PasswordHash = passwordHash;
            DisplayName  = displayName;
            Role         = role;
            Status       = UserStatus.Active;
            Tokens       = new HashSet<Token>();
        }

        // === BEHAVIORS (không chứa logic nghiệp vụ phức tạp) ===

        public void UpdateDisplayName(string newDisplayName)
        {
            if (string.IsNullOrWhiteSpace(newDisplayName)) throw new ArgumentException("DisplayName is required.");
            DisplayName = newDisplayName;
            UpdatedAt   = DateTimeOffset.UtcNow;
        }

        public void ChangePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash)) throw new ArgumentException("PasswordHash is required.");
            PasswordHash = newPasswordHash;
            UpdatedAt    = DateTimeOffset.UtcNow;
        }

        public void ChangeStatus(UserStatus newStatus)
        {
            Status    = newStatus;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        // Soft delete: ghi nhận thời điểm xóa
        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 Token.cs — `Entities/Identity/Token.cs`

```csharp
// ⚠️ DBML Note: Token = 1 session đăng nhập, chỉ lưu Refresh Token trong DB (không lưu Access Token vì thời hạn ngắn ~15p).
// Hard delete định kỳ → KHÔNG có DeletedAt. Chỉ kế thừa BaseEntity (không có UpdatedAt vì token không update).
// Token có revoked_at riêng để biết khi nào bị thu hồi.

using System;
using Spielhub.Common;

namespace Spielhub.Entities.Identity
{
    public class Token : BaseEntity
    {
        // FK → users.id (not null)
        public long UserId { get; private set; }

        // varchar(500) not null unique
        public string RefreshToken { get; private set; }

        // timestamptz not null
        public DateTimeOffset RefreshExpiresAt { get; private set; }

        // timestamptz nullable — null = session đang active
        public DateTimeOffset? RevokedAt { get; private set; }

        // varchar(255) nullable — User-Agent hoặc tên thiết bị
        public string? DeviceInfo { get; private set; }

        // KHÔNG có navigation property ngược về User (1 chiều)

        protected Token() { }

        public Token(long userId, string refreshToken, DateTimeOffset refreshExpiresAt, string? deviceInfo = null) : base()
        {
            if (string.IsNullOrWhiteSpace(refreshToken)) throw new ArgumentException("RefreshToken is required.");

            UserId             = userId;
            RefreshToken       = refreshToken;
            RefreshExpiresAt   = refreshExpiresAt;
            DeviceInfo         = deviceInfo;
        }

        // Behavior: Thu hồi token (logout)
        public void Revoke()
        {
            RevokedAt = DateTimeOffset.UtcNow;
        }

        // Query helper — Service layer sẽ dùng
        public bool IsActive() => RevokedAt is null && RefreshExpiresAt > DateTimeOffset.UtcNow;
    }
}
```

---

## Domain: Community

### 📄 UserProfile.cs — `Entities/Community/UserProfile.cs`

```csharp
// ⚠️ Đổi tên từ player_profiles → UserProfile (theo quyết định thiết kế).
// Admin không cần Profile. Service layer sẽ tự tạo UserProfile khi đăng ký nếu Role = Player | Publisher.
// delete: restrict (DBML) → Không xóa cascade. User muốn xóa phải xóa Profile trước.

using System;
using Spielhub.Common;

namespace Spielhub.Entities.Community
{
    public class UserProfile : BaseEntity
    {
        // FK → users.id not null unique (1-1)
        // Không đặt [ForeignKey] annotation — để Fluent API cấu hình trong UserProfileConfiguration
        public long UserId { get; private set; }

        // varchar(500) nullable
        public string? AvatarUrl { get; private set; }

        // varchar(500) nullable
        public string? BannerUrl { get; private set; }

        // text nullable
        public string? Bio { get; private set; }

        // varchar(100) nullable
        public string? Location { get; private set; }

        // timestamptz nullable (soft delete đồng bộ với User)
        public DateTimeOffset? DeletedAt { get; private set; }

        // Navigation ngược về User (Dependent → Principal trong quan hệ 1-1)
        // BẮT BUỘC theo quy tắc: Dependent phải có cả FK (UserId) lẫn virtual navigation
        // EF Core cần cái này để biết cách resolve quan hệ 1-1
        public virtual User User { get; private set; }

        protected UserProfile() { }

        // Constructor: chỉ cần UserId, toàn bộ fields còn lại nullable
        public UserProfile(long userId) : base()
        {
            UserId = userId;
        }

        public void UpdateProfile(string? avatarUrl, string? bannerUrl, string? bio, string? location)
        {
            AvatarUrl = avatarUrl;
            BannerUrl = bannerUrl;
            Bio       = bio;
            Location  = location;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 Follow.cs — `Entities/Community/Follow.cs`

```csharp
// ⚠️ DBML: Composite PK (follower_id, following_id). Không có surrogate Id.
// → KHÔNG kế thừa BaseEntity (vì không có Id riêng, không có UpdatedAt).
// Hard delete khi unfollow.

using System;
using Spielhub.Enums;

namespace Spielhub.Entities.Community
{
    public class Follow
    {
        // Composite PK — cấu hình trong FluentAPI
        public long FollowerId { get; private set; }
        public long FollowingId { get; private set; }

        // Enum follow_status not null default 'following'
        public FollowStatus Status { get; private set; }

        // timestamptz not null
        public DateTimeOffset CreatedAt { get; private set; }

        protected Follow() { }

        public Follow(long followerId, long followingId) 
        {
            FollowerId  = followerId;
            FollowingId = followingId;
            Status      = FollowStatus.Following;
            CreatedAt   = DateTimeOffset.UtcNow;
        }

        // Behavior: Block người này
        public void Block()
        {
            Status = FollowStatus.Blocked;
        }
    }
}
```

---

### 📄 Presence.cs — `Entities/Community/Presence.cs`

```csharp
// ⚠️ DBML Note: Không có created_at. Bản chất là "trạng thái hiện tại".
// Upsert pattern: 1 record/user, chỉ UPDATE, không INSERT mới.
// Hard delete khi user bị xóa (cascade từ users).

using System;
using Spielhub.Common;
using Spielhub.Enums;

namespace Spielhub.Entities.Community
{
    public class Presence : BaseEntity
    {
        // FK → users.id not null unique
        public long UserId { get; private set; }

        // Enum presence_status not null default 'offline'
        public PresenceStatus Status { get; private set; }

        // FK → games.id nullable (đang chơi game nào)
        public long? CurrentGameId { get; private set; }

        // timestamptz nullable — cập nhật khi disconnect
        public DateTimeOffset? LastSeenAt { get; private set; }

        // timestamptz not null — override UpdatedAt từ BaseEntity (bắt buộc có giá trị)
        // Presence dùng UpdatedAt (đã có trong BaseEntity) — không cần thêm

        protected Presence() { }

        public Presence(long userId) : base()
        {
            UserId = userId;
            Status = PresenceStatus.Offline;
        }

        // Behavior: Khi user connect vào hệ thống (vào sảnh chính, chưa vào game)
        // KHÔNG nhận gameId — đây là sự kiện kết nối, không phải sự kiện vào game
        public void GoOnline()
        {
            Status        = PresenceStatus.Online;
            CurrentGameId = null;
            UpdatedAt     = DateTimeOffset.UtcNow;
        }

        // Behavior: Khi match bắt đầu — được gọi từ Match domain, không phải từ login
        // Tương tự cách Riot hoạt động: client join match → server set InMatch
        public void JoinMatch(long matchId)
        {
            Status        = PresenceStatus.InMatch;
            CurrentGameId = matchId;
            UpdatedAt     = DateTimeOffset.UtcNow;
        }

        // Behavior: Khi match kết thúc → trở về Online (vẫn còn kết nối, chỉ ra khỏi game)
        public void LeaveMatch()
        {
            Status        = PresenceStatus.Online;
            CurrentGameId = null;
            UpdatedAt     = DateTimeOffset.UtcNow;
        }

        // Behavior: Khi disconnect hoặc heartbeat timeout (ghi lại thời điểm mất kết nối)
        public void GoOffline()
        {
            Status        = PresenceStatus.Offline;
            CurrentGameId = null;
            LastSeenAt    = DateTimeOffset.UtcNow;
            UpdatedAt     = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 Notification.cs — `Entities/Community/Notification.cs`

```csharp
// ⚠️ Polymorphic reference: reference_type + reference_id — không có FK DB-level.
// Hard delete khi status = archived.

using System;
using Spielhub.Common;
using Spielhub.Enums;

namespace Spielhub.Entities.Community
{
    public class Notification : BaseEntity
    {
        // FK → users.id not null
        public long UserId { get; private set; }

        // varchar(50) not null — follow | match_invite | tournament | achievement
        public string Type { get; private set; }

        // varchar(200) not null
        public string Title { get; private set; }

        // text not null
        public string Message { get; private set; }

        // Enum not null default 'unread'
        public NotificationStatus Status { get; private set; }

        // varchar(50) nullable — Polymorphic: tên bảng nguồn
        public string? ReferenceType { get; private set; }

        // bigint nullable — Polymorphic: ID bản ghi nguồn (không có DB FK)
        public long? ReferenceId { get; private set; }

        // timestamptz nullable
        public DateTimeOffset? ReadAt { get; private set; }

        protected Notification() { }

        public Notification(long userId, string type, string title, string message,
                            string? referenceType = null, long? referenceId = null) : base()
        {
            UserId        = userId;
            Type          = type;
            Title         = title;
            Message       = message;
            Status        = NotificationStatus.Unread;
            ReferenceType = referenceType;
            ReferenceId   = referenceId;
        }

        public void MarkAsRead()
        {
            Status    = NotificationStatus.Read;
            ReadAt    = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Archive()
        {
            Status    = NotificationStatus.Archived;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

## Domain: Game

### 📄 Game.cs — `Entities/Game/Game.cs`

```csharp
// ⚠️ Game có cả is_active (tạm ẩn/hiện) lẫn deleted_at (soft delete vĩnh viễn).
// created_by → FK đến users.id, delete: restrict.

using System;
using Spielhub.Common;

namespace Spielhub.Entities.Game
{
    public class Game : BaseEntity
    {
        // varchar(100) not null unique
        public string Name { get; private set; }

        // varchar(120) not null unique
        public string Slug { get; private set; }

        // text nullable
        public string? Description { get; private set; }

        // boolean not null default true
        // is_active ≠ soft delete — có thể bật/tắt tạm thời
        public bool IsActive { get; private set; }

        // varchar(255) not null unique — HMAC-SHA256 key
        public string SecretApiKey { get; private set; }

        // FK → users.id not null — Publisher sở hữu game
        public long CreatedBy { get; private set; }

        // timestamptz nullable — soft delete vĩnh viễn
        public DateTimeOffset? DeletedAt { get; private set; }

        protected Game() { }

        public Game(string name, string slug, long createdBy, string secretApiKey,
                    string? description = null) : base()
        {
            if (string.IsNullOrWhiteSpace(name))         throw new ArgumentException("Name is required.");
            if (string.IsNullOrWhiteSpace(slug))         throw new ArgumentException("Slug is required.");
            if (string.IsNullOrWhiteSpace(secretApiKey)) throw new ArgumentException("SecretApiKey is required.");

            Name         = name;
            Slug         = slug;
            CreatedBy    = createdBy;
            SecretApiKey = secretApiKey;
            Description  = description;
            IsActive     = true;
        }

        public void UpdateInfo(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
            Name        = name;
            Description = description;
            UpdatedAt   = DateTimeOffset.UtcNow;
        }

        public void Deactivate()
        {
            IsActive  = false;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Activate()
        {
            IsActive  = true;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 GameReview.cs — `Entities/Game/GameReview.cs`

```csharp
// ⚠️ DBML: Unique(game_id, user_id) — mỗi user chỉ review 1 lần/game.
// CHECK constraint: rating 1–5 → cấu hình trong FluentAPI.

using System;
using Spielhub.Common;

namespace Spielhub.Entities.Game
{
    public class GameReview : BaseEntity
    {
        public long GameId { get; private set; }
        public long UserId { get; private set; }

        // int not null — CHECK(rating >= 1 AND rating <= 5) trong FluentAPI
        public int Rating { get; private set; }

        // text nullable
        public string? Comment { get; private set; }

        protected GameReview() { }

        public GameReview(long gameId, long userId, int rating, string? comment = null) : base()
        {
            if (rating < 1 || rating > 5) throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be 1–5.");

            GameId  = gameId;
            UserId  = userId;
            Rating  = rating;
            Comment = comment;
        }

        public void UpdateReview(int rating, string? comment)
        {
            if (rating < 1 || rating > 5) throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be 1–5.");
            Rating    = rating;
            Comment   = comment;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 Achievement.cs — `Entities/Game/Achievement.cs`

```csharp
// target_stat_key + threshold_value: null = Direct Unlock, not null = Progressive.

using System;
using Spielhub.Common;

namespace Spielhub.Entities.Game
{
    public class Achievement : BaseEntity
    {
        public long GameId { get; private set; }

        // varchar(100) not null — Unique trong game, VD: ACH_WIN_FIRST_MATCH
        public string AchievementKey { get; private set; }

        // varchar(150) not null
        public string Name { get; private set; }

        // text nullable — Display only, không parse
        public string? Description { get; private set; }

        // text nullable — Mô tả điều kiện cho người chơi đọc
        public string? Criteria { get; private set; }

        // varchar(500) nullable
        public string? IconUrl { get; private set; }

        // varchar(100) nullable — null = Direct Unlock
        public string? TargetStatKey { get; private set; }

        // int nullable — null = Direct Unlock, not null = ngưỡng tích lũy
        public int? ThresholdValue { get; private set; }

        // boolean not null default true
        public bool IsActive { get; private set; }

        // timestamptz nullable — soft delete
        public DateTimeOffset? DeletedAt { get; private set; }

        protected Achievement() { }

        public Achievement(long gameId, string achievementKey, string name,
                           string? targetStatKey = null, int? thresholdValue = null,
                           string? description = null, string? criteria = null,
                           string? iconUrl = null) : base()
        {
            if (string.IsNullOrWhiteSpace(achievementKey)) throw new ArgumentException("AchievementKey is required.");
            if (string.IsNullOrWhiteSpace(name))           throw new ArgumentException("Name is required.");

            GameId         = gameId;
            AchievementKey = achievementKey;
            Name           = name;
            Description    = description;
            Criteria       = criteria;
            IconUrl        = iconUrl;
            TargetStatKey  = targetStatKey;
            ThresholdValue = thresholdValue;
            IsActive       = true;
        }

        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            IsActive  = false;
        }
    }
}
```

---

### 📄 PlayerAchievement.cs — `Entities/Game/PlayerAchievement.cs`

```csharp
// ⚠️ Junction table — Composite PK (player_profile_id, achievement_id).
// KHÔNG kế thừa BaseEntity.

using System;
using Spielhub.Enums;

namespace Spielhub.Entities.Game
{
    public class PlayerAchievement
    {
        // Composite PK — cấu hình trong FluentAPI
        public long UserProfileId { get; private set; }   // tên map theo entity mới (UserProfile)
        public long AchievementId { get; private set; }

        // timestamptz not null
        public DateTimeOffset UnlockedAt { get; private set; }

        // varchar(50) not null — system | admin | manual
        public string UnlockSource { get; private set; }

        protected PlayerAchievement() { }

        public PlayerAchievement(long userProfileId, long achievementId, string unlockSource)
        {
            if (string.IsNullOrWhiteSpace(unlockSource)) throw new ArgumentException("UnlockSource is required.");
            UserProfileId = userProfileId;
            AchievementId = achievementId;
            UnlockSource  = unlockSource;
            UnlockedAt    = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 PlayerStatValue.cs — `Entities/Game/PlayerStatValue.cs`

```csharp
// Key-value store cho Achievement tracking.
// Unique(player_profile_id, game_id, stat_key).
// current_value: chỉ tăng (monotonic counter).

using System;
using Spielhub.Common;

namespace Spielhub.Entities.Game
{
    public class PlayerStatValue : BaseEntity
    {
        public long UserProfileId { get; private set; }
        public long GameId { get; private set; }

        // varchar(100) not null — VD: stat_total_kills
        public string StatKey { get; private set; }

        // int not null default 0
        public int CurrentValue { get; private set; }

        protected PlayerStatValue() { }

        public PlayerStatValue(long userProfileId, long gameId, string statKey) : base()
        {
            if (string.IsNullOrWhiteSpace(statKey)) throw new ArgumentException("StatKey is required.");
            UserProfileId = userProfileId;
            GameId        = gameId;
            StatKey       = statKey;
            CurrentValue  = 0;
        }

        // Chỉ tăng, không giảm — monotonic counter
        public void Increment(int amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive.");
            CurrentValue += amount;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

## Domain: Tournament

### 📄 Team.cs — `Entities/Tournament/Team.cs`

```csharp
using System;
using Spielhub.Common;

namespace Spielhub.Entities.Tournament
{
    public class Team : BaseEntity
    {
        public long GameId { get; private set; }
        public string Name { get; private set; }

        // varchar(20) nullable
        public string? Tag { get; private set; }

        public string? Description { get; private set; }

        // FK → users.id not null, delete: restrict
        public long CreatedBy { get; private set; }

        public DateTimeOffset? DeletedAt { get; private set; }

        protected Team() { }

        public Team(long gameId, string name, long createdBy,
                    string? tag = null, string? description = null) : base()
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
            GameId      = gameId;
            Name        = name;
            CreatedBy   = createdBy;
            Tag         = tag;
            Description = description;
        }

        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 TeamMember.cs — `Entities/Tournament/TeamMember.cs`

```csharp
// ⚠️ Composite PK (team_id, player_profile_id).
// KHÔNG kế thừa BaseEntity.
// Business Rule "1 player chỉ ở 1 team/game" → enforce tại Service layer.

using System;

namespace Spielhub.Entities.Tournament
{
    public class TeamMember
    {
        public long TeamId { get; private set; }
        public long UserProfileId { get; private set; }

        // varchar(30) not null default 'member'
        public string Role { get; private set; }

        public DateTimeOffset JoinedAt { get; private set; }

        protected TeamMember() { }

        public TeamMember(long teamId, long userProfileId, string role = "member")
        {
            TeamId        = teamId;
            UserProfileId = userProfileId;
            Role          = role;
            JoinedAt      = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 Tournament.cs — `Entities/Tournament/Tournament.cs`

```csharp
using System;
using Spielhub.Common;
using Spielhub.Enums;

namespace Spielhub.Entities.Tournament
{
    public class Tournament : BaseEntity
    {
        public long GameId { get; private set; }
        public string Name { get; private set; }
        public string? Description { get; private set; }
        public TournamentStatus Status { get; private set; }
        public TournamentFormat Format { get; private set; }

        // int nullable — null = không giới hạn
        public int? MaxTeams { get; private set; }
        public int? MaxPlayers { get; private set; }

        public DateTimeOffset? StartAt { get; private set; }
        public DateTimeOffset? EndAt { get; private set; }

        // FK → users.id not null — phải là Publisher sở hữu game đó
        public long CreatedBy { get; private set; }

        public DateTimeOffset? DeletedAt { get; private set; }

        protected Tournament() { }

        public Tournament(long gameId, string name, TournamentFormat format, long createdBy,
                          string? description = null, int? maxTeams = null, int? maxPlayers = null,
                          DateTimeOffset? startAt = null, DateTimeOffset? endAt = null) : base()
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");

            GameId      = gameId;
            Name        = name;
            Format      = format;
            CreatedBy   = createdBy;
            Description = description;
            MaxTeams    = maxTeams;
            MaxPlayers  = maxPlayers;
            StartAt     = startAt;
            EndAt       = endAt;
            Status      = TournamentStatus.Draft;
        }

        public void ChangeStatus(TournamentStatus newStatus)
        {
            Status    = newStatus;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void SoftDelete()
        {
            DeletedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 TournamentRegistration.cs — `Entities/Tournament/TournamentRegistration.cs`

```csharp
using System;
using Spielhub.Common;
using Spielhub.Enums;

namespace Spielhub.Entities.Tournament
{
    public class TournamentRegistration : BaseEntity
    {
        public long TournamentId { get; private set; }
        public long TeamId { get; private set; }
        public RegistrationStatus Status { get; private set; }
        public DateTimeOffset RegisteredAt { get; private set; }

        // FK → users.id nullable — null = chưa ai xem xét
        public long? ReviewedBy { get; private set; }

        public DateTimeOffset? ReviewedAt { get; private set; }

        protected TournamentRegistration() { }

        public TournamentRegistration(long tournamentId, long teamId) : base()
        {
            TournamentId  = tournamentId;
            TeamId        = teamId;
            Status        = RegistrationStatus.Pending;
            RegisteredAt  = DateTimeOffset.UtcNow;
        }

        public void Approve(long reviewedBy)
        {
            Status     = RegistrationStatus.Approved;
            ReviewedBy = reviewedBy;
            ReviewedAt = DateTimeOffset.UtcNow;
            UpdatedAt  = DateTimeOffset.UtcNow;
        }

        public void Reject(long reviewedBy)
        {
            Status     = RegistrationStatus.Rejected;
            ReviewedBy = reviewedBy;
            ReviewedAt = DateTimeOffset.UtcNow;
            UpdatedAt  = DateTimeOffset.UtcNow;
        }

        public void Withdraw()
        {
            Status    = RegistrationStatus.Withdrawn;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

## Domain: Match

### 📄 Match.cs — `Entities/Match/Match.cs`

```csharp
using System;
using System.Collections.Generic;
using Spielhub.Common;
using Spielhub.Enums;

namespace Spielhub.Entities.Match
{
    public class Match : BaseEntity
    {
        public long GameId { get; private set; }

        // bigint nullable — null = casual match ngoài tournament
        // SetNull: Match vẫn tồn tại nếu Tournament bị xóa
        public long? TournamentId { get; private set; }

        public MatchStatus Status { get; private set; }
        public MatchMode Mode { get; private set; }

        public DateTimeOffset? StartedAt { get; private set; }
        public DateTimeOffset? EndedAt { get; private set; }

        // FK → users.id not null
        public long CreatedBy { get; private set; }

        // Quan hệ 1-N: Match 1 → n MatchParticipant
        // Composition: Participant không có nghĩa nếu không có Match (Cascade delete)
        // virtual + ICollection + HashSet — theo đúng quy tắc
        public virtual ICollection<MatchParticipant> Participants { get; private set; }

        protected Match()
        {
            Participants = new HashSet<MatchParticipant>();
        }

        public Match(long gameId, MatchMode mode, long createdBy,
                     long? tournamentId = null) : base()
        {
            GameId       = gameId;
            Mode         = mode;
            CreatedBy    = createdBy;
            TournamentId = tournamentId;
            Status       = MatchStatus.Draft;
            Participants = new HashSet<MatchParticipant>();
        }

        public void Start()
        {
            Status    = MatchStatus.InProgress;
            StartedAt = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Complete()
        {
            Status    = MatchStatus.Completed;
            EndedAt   = DateTimeOffset.UtcNow;
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        public void Cancel()
        {
            Status    = MatchStatus.Cancelled;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 MatchParticipant.cs — `Entities/Match/MatchParticipant.cs`

```csharp
// ⚠️ Polymorphic: participant_type = "player" hoặc "team".
// CHECK constraint: (player_profile_id IS NOT NULL AND team_id IS NULL) OR (team_id IS NOT NULL AND player_profile_id IS NULL)
// Cấu hình bằng HasCheckConstraint trong FluentAPI.

using System;
using Spielhub.Common;

namespace Spielhub.Entities.Match
{
    public class MatchParticipant : BaseEntity
    {
        public long MatchId { get; private set; }

        // varchar(20) not null — "player" | "team"
        public string ParticipantType { get; private set; }

        // nullable — not null khi ParticipantType = "player"
        public long? UserProfileId { get; private set; }

        // nullable — not null khi ParticipantType = "team"
        public long? TeamId { get; private set; }

        // decimal(18,2) nullable
        public decimal? Score { get; private set; }

        // int nullable — 1 = nhất
        public int? Ranking { get; private set; }

        // int nullable — null = game không dùng ELO
        public int? EloDelta { get; private set; }

        // varchar(20) nullable — win | lose | draw | quit
        public string? Result { get; private set; }

        protected MatchParticipant() { }

        // Factory static method thay vì overload constructor nhiều
        public static MatchParticipant CreateForPlayer(long matchId, long userProfileId)
        {
            return new MatchParticipant
            {
                MatchId         = matchId,
                ParticipantType = "player",
                UserProfileId   = userProfileId,
            };
        }

        public static MatchParticipant CreateForTeam(long matchId, long teamId)
        {
            return new MatchParticipant
            {
                MatchId         = matchId,
                ParticipantType = "team",
                TeamId          = teamId,
            };
        }

        public void RecordResult(decimal score, int ranking, string result, int? eloDelta = null)
        {
            Score     = score;
            Ranking   = ranking;
            Result    = result;
            EloDelta  = eloDelta;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

## Domain: Ranking

### 📄 Leaderboard.cs — `Entities/Ranking/Leaderboard.cs`

```csharp
using System;
using Spielhub.Common;
using Spielhub.Enums;

namespace Spielhub.Entities.Ranking
{
    public class Leaderboard : BaseEntity
    {
        // bigint nullable — null khi scope = global
        public long? GameId { get; private set; }

        // bigint nullable — null khi scope != tournament
        public long? TournamentId { get; private set; }

        public LeaderboardScope Scope { get; private set; }

        // varchar(150) not null
        public string Name { get; private set; }

        public string? Description { get; private set; }

        // boolean not null default true
        public bool IsActive { get; private set; }

        protected Leaderboard() { }

        public Leaderboard(string name, LeaderboardScope scope,
                           long? gameId = null, long? tournamentId = null,
                           string? description = null) : base()
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
            Name         = name;
            Scope        = scope;
            GameId       = gameId;
            TournamentId = tournamentId;
            Description  = description;
            IsActive     = true;
        }
    }
}
```

---

### 📄 LeaderboardEntry.cs — `Entities/Ranking/LeaderboardEntry.cs`

```csharp
// ⚠️ Unique(leaderboard_id, player_profile_id).
// Không có CreatedAt — chỉ có UpdatedAt (cập nhật liên tục từ Redis).
// KHÔNG kế thừa BaseEntity đầy đủ — tự quản Id + UpdatedAt.

using System;

namespace Spielhub.Entities.Ranking
{
    public class LeaderboardEntry
    {
        public long Id { get; private set; }

        public long LeaderboardId { get; private set; }
        public long UserProfileId { get; private set; }

        // decimal(18,2) not null default 0
        public decimal Score { get; private set; }

        // int nullable — null = chưa xếp hạng
        public int? Rank { get; private set; }

        // timestamptz not null — cập nhật từ Redis Write-Behind Worker
        public DateTimeOffset UpdatedAt { get; private set; }

        protected LeaderboardEntry() { }

        public LeaderboardEntry(long leaderboardId, long userProfileId)
        {
            LeaderboardId = leaderboardId;
            UserProfileId = userProfileId;
            Score         = 0;
            UpdatedAt     = DateTimeOffset.UtcNow;
        }

        public void UpdateScore(decimal newScore, int? rank)
        {
            Score     = newScore;
            Rank      = rank;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

### 📄 PlayerStatistic.cs — `Entities/Game/PlayerStatistic.cs`

```csharp
// Aggregate stats — Unique(player_profile_id, game_id).
// Không có CreatedAt, không có DeletedAt (hard delete khi user bị xóa).

using System;

namespace Spielhub.Entities.Game
{
    public class PlayerStatistic
    {
        public long Id { get; private set; }
        public long UserProfileId { get; private set; }
        public long GameId { get; private set; }

        // int not null default 0
        public int TotalMatches { get; private set; }
        public int TotalWins { get; private set; }
        public int TotalLosses { get; private set; }
        public int TotalDraws { get; private set; }

        // decimal(18,2) not null default 0
        public decimal TotalScore { get; private set; }

        // int not null default 0 — phút
        public int PlayTimeMinutes { get; private set; }

        // timestamptz not null
        public DateTimeOffset UpdatedAt { get; private set; }

        protected PlayerStatistic() { }

        public PlayerStatistic(long userProfileId, long gameId)
        {
            UserProfileId = userProfileId;
            GameId        = gameId;
            UpdatedAt     = DateTimeOffset.UtcNow;
        }

        // Gọi sau khi 1 match kết thúc
        public void ApplyMatchResult(bool isWin, bool isDraw, decimal score, int playTimeMinutes)
        {
            TotalMatches    += 1;
            TotalScore      += score;
            PlayTimeMinutes += playTimeMinutes;

            if (isDraw)     TotalDraws  += 1;
            else if (isWin) TotalWins   += 1;
            else            TotalLosses += 1;

            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
```

---

## Những điểm cần review khi gõ xong

> [!WARNING]
> **DBML cần xem xét chỉnh sửa:** Cột `player_profiles` trong DBML đang kết nối `follows`, `player_achievements`, `team_members` theo `player_profile_id`. Sau khi đổi sang `UserProfile`, cần rename FK này trong DBML thành `user_profile_id` cho nhất quán.

> [!NOTE]
> **`MatchParticipant`** dùng **static factory method** thay vì overload constructor vì có 2 loại participant khác nhau (player/team). Đây là pattern EF Core-friendly: không cần public constructor nhận nhiều nullable parameter.

> [!TIP]
> **Khi nào KHÔNG kế thừa BaseEntity:**  
> - Composite PK: `Follow`, `TeamMember`, `PlayerAchievement`  
> - Không có `CreatedAt` chuẩn: `LeaderboardEntry`, `PlayerStatistic`  
> Các class này tự khai báo fields cần thiết.

> [!IMPORTANT]
> **Về kiểu dữ liệu Enum trong PostgreSQL + EF Core:**  
> EF Core + Npgsql mặc định lưu Enum dưới dạng **int** trong DB. Nhưng DBML định nghĩa Enum là **PostgreSQL native enum type** (VD: `user_role`). Khi bạn bắt đầu cấu hình `DbContext`, cần chọn: lưu dưới dạng `int` (đơn giản) hay native Postgres enum (cần thêm config Npgsql). Quyết định này ảnh hưởng đến file `...Configuration.cs`.
