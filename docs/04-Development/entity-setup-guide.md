# EF Core Setup Guide — Spielhub

Tài liệu này tóm tắt cách cài đặt và cấu hình EF Core cho dự án Spielhub.
Không liệt kê lại định nghĩa Entity (xem code trực tiếp trong `Entities/`).

---

## 1. Cài đặt Package

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

---

## 2. Cấu trúc liên quan EF Core trong Project

```
src/Spielhub/
├── Common/
│   └── BaseEntity.cs        ← abstract class thuần C#, không có EF Core dependency
├── Entities/                ← thuần C#, không có Data Annotations EF Core
├── Data/
│   ├── AppDbContext.cs      ← DbContext chính
│   └── Configurations/      ← 1 file .cs / Entity, kế thừa IEntityTypeConfiguration<T>
```

---

## 3. AppDbContext

```csharp
// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSet cho từng Entity
    public DbSet<User> Users => Set<User>();
    public DbSet<Token> Tokens => Set<Token>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    // ... các Entity khác

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Quét tự động tất cả IEntityTypeConfiguration<T> trong Assembly
        // Không cần thêm dòng nào khi có Entity mới — chỉ cần tạo file Configuration tương ứng
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
```

---

## 4. Đăng ký DbContext trong Program.cs

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
```

```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=spielhub;Username=postgres;Password=yourpassword"
  }
}
```

---

## 5. Pattern file Configuration (IEntityTypeConfiguration)

Mỗi Entity có 1 file riêng trong `Data/Configurations/`.
Entity file thuần C# — toàn bộ cấu hình DB đặt ở đây.

```csharp
// Data/Configurations/UserConfiguration.cs
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email).IsRequired().HasMaxLength(255);
        builder.Property(x => x.Username).IsRequired().HasMaxLength(50);
        builder.Property(x => x.PasswordHash).IsRequired().HasMaxLength(255);
        builder.Property(x => x.DisplayName).IsRequired().HasMaxLength(100);

        // Enum lưu dưới dạng string trong PostgreSQL
        builder.Property(x => x.Role)
               .HasConversion<string>()
               .IsRequired();
        builder.Property(x => x.Status)
               .HasConversion<string>()
               .IsRequired();

        // Unique Index
        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Username).IsUnique();

        // Soft Delete Global Query Filter — tự động bỏ qua bản ghi đã xóa trong mọi query
        builder.HasQueryFilter(x => x.DeletedAt == null);

        // Quan hệ 1-N: User → Tokens (Composition)
        builder.HasMany(u => u.Tokens)
               .WithOne()               // Token không có navigation ngược về User
               .HasForeignKey(t => t.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        // Quan hệ 1-1: User → UserProfile
        builder.HasOne(u => u.Profile)
               .WithOne(p => p.User)
               .HasForeignKey<UserProfile>(p => p.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
```

---

## 6. Cấu hình Composite PK (cho Junction Table)

Các bảng không kế thừa BaseEntity có Composite PK:
`Follow`, `PlayerAchievement`, `TeamMember`

```csharp
// Data/Configurations/TeamMemberConfiguration.cs
public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> builder)
    {
        builder.ToTable("team_members");

        // Composite PK
        builder.HasKey(x => new { x.TeamId, x.UserProfileId });

        // Enum Role lưu dạng string
        builder.Property(x => x.Role)
               .HasConversion<string>()
               .IsRequired();

        // Quan hệ: TeamMember → Team (delete: cascade)
        builder.HasOne(m => m.Team)
               .WithMany(t => t.Members)
               .HasForeignKey(m => m.TeamId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
```

---

## 7. CHECK Constraint (cho MatchParticipant)

EF Core hỗ trợ CHECK constraint qua `HasCheckConstraint`:

```csharp
builder.HasCheckConstraint("chk_participant_type",
    "(participant_type = 'player' AND user_profile_id IS NOT NULL AND team_id IS NULL) OR " +
    "(participant_type = 'team' AND team_id IS NOT NULL AND user_profile_id IS NULL)");
```

---

## 8. Quy tắc DeleteBehavior

| Quan hệ | DeleteBehavior | Ý nghĩa |
|---|---|---|
| `tokens → users` | `Cascade` | Xóa User → xóa hết Token |
| `user_profiles → users` | `Restrict` | Xóa User → báo lỗi nếu còn Profile |
| `match_participants → matches` | `Cascade` | Xóa Match → xóa Participant |
| `matches.tournament_id → tournaments` | `SetNull` | Xóa Tournament → Match vẫn tồn tại, `TournamentId = null` |
| `games.created_by → users` | `Restrict` | Không được xóa User nếu còn Game |
| `team_members → teams` | `Cascade` | Xóa Team → xóa hết thành viên |

---

## 9. Migration

```bash
# Tạo migration mới
dotnet ef migrations add InitialCreate

# Áp dụng lên DB
dotnet ef database update

# Xem SQL trước khi chạy
dotnet ef migrations script
```

---

## 10. Lưu ý Enum với PostgreSQL (Npgsql)

Mặc định EF Core + Npgsql lưu Enum dưới dạng **string** khi dùng `.HasConversion<string>()`.

Nếu muốn dùng **PostgreSQL native enum type** (như khai báo trong DBML):
```csharp
// Trong AppDbContext.OnModelCreating — đăng ký trước ApplyConfigurations
modelBuilder.HasPostgresEnum<UserRole>();
modelBuilder.HasPostgresEnum<UserStatus>();
// ...
```

> Tuy nhiên, **khuyến nghị giai đoạn đầu**: dùng `.HasConversion<string>()` đơn giản hơn,
> không cần migration thêm cho PostgreSQL enum type, dễ debug và đọc dữ liệu trong DB.
