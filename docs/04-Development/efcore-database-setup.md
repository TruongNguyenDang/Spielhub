# EF Core & Database Setup — Spielhub

Tài liệu kỹ thuật tóm tắt các quyết định setup EF Core, connection, migration và notes cần nhớ.
Code chi tiết xem ở file `.cs` tương ứng trong project.

---

## 1. Packages

```bash
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package EFCore.NamingConventions      # auto snake_case — không cần HasColumnName thủ công
dotnet tool install --global dotnet-ef
```

### Packages bổ sung — xem xét theo nhu cầu

| Package | Tác dụng | Khi nào dùng |
|---|---|---|
| `EntityFramework.Exceptions` | Biến DB errors (duplicate key, FK violation...) thành typed exceptions (`UniqueConstraintException`, `ForeignKeyConstraintException`) thay vì `DbUpdateException` chung | **Nên dùng sớm** — giúp Global Exception Handler phân biệt lỗi rõ hơn |
| `EFCore.BulkExtensions` | Bulk insert/update/delete hiệu năng cao — thay `SaveChanges()` khi xử lý lượng lớn records | Khi cần import dữ liệu lớn, seed data nhiều, batch processing |
| `System.Linq.Dynamic.Core` (DynamicLinq) | `Where`, `OrderBy` bằng string runtime — `query.Where("Price > 100 && Category == @0", cat)` | Khi làm grid/search động, filter do user tự cấu hình |
| `Audit.EntityFramework.Core` | Tự động ghi log entity changes (insert/update/delete) kèm old value, new value, user thực hiện | Khi cần audit trail — ai sửa gì lúc nào |

---

## 2. Connection String

**`appsettings.Development.json`** (không commit — thêm vào `.gitignore`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=spielhub_dev;Username=postgres;Password=..."
  }
}
```

---

## 3. Program.cs — Đăng ký DbContext (DI)

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
           .UseSnakeCaseNamingConventions()   // EFCore.NamingConventions
           .EnableSensitiveDataLogging()       // chỉ bật khi dev
);
```

> **`AddDbContext` là Dependency Injection** — đăng ký `AppDbContext` vào DI container (Scoped lifecycle).
> Mọi class cần DbContext chỉ cần khai báo vào constructor, framework tự inject.
>
> **Top-level statements** (không có `static void Main()`): .NET 6+ feature — compiler tự tạo `Main()` ẩn.

---

## 4. Naming Convention

Với `.UseSnakeCaseNamingConventions()`:
- Property `PasswordHash` → cột `password_hash` (tự động)
- Property `CreatedAt` → cột `created_at` (tự động)
- Tên bảng: class `User` → `user` (singular) — **vẫn cần `ToTable("users")`** nếu muốn plural

Không cần `.HasColumnName()` thủ công cho từng property.

---

## 5. Configuration Pattern (Fluent API)

Mỗi Entity có 1 file `*Config.cs` trong `Data/Configurations/`.
Tất cả implement `IEntityTypeConfiguration<T>` → được `ApplyConfigurationsFromAssembly` tự load.

> EF Core chỉ tạo bảng cho entity nào có `DbSet` + `Configuration` tương ứng.
> Migration hoàn toàn incremental — có thể viết vài config, migrate trước rồi bổ sung sau.

**Thứ tự các dòng trong mỗi Configure method (theo convention + IDE gợi ý):**
1. `ToTable` + `HasCheckConstraint` (ràng buộc cấp bảng)
2. `HasKey`
3. `Property` definitions
4. `HasIndex`
5. Relationships (`HasOne/HasMany/WithOne/WithMany`)
6. `HasQueryFilter`

---

## 6. Fluent API — Notes kỹ thuật

### HasOne / HasMany / WithOne / WithMany

Luôn bắt đầu từ entity đang configure:
- `HasOne(x => x.Match).WithMany(m => m.Participants)` — MatchParticipant → Match (1-N)
- `HasMany(x => x.Tokens).WithOne()` — User → Token, chiều Token không có nav object

### DeleteBehavior

| Behavior | Ý nghĩa |
|---|---|
| `Cascade` | Xóa Cha → xóa hết Con theo |
| `Restrict` | Xóa Cha → lỗi nếu còn Con đang tham chiếu (phải xóa Con trước) |
| `SetNull` | Xóa Cha → Con vẫn tồn tại, FK nullable thành `null` |

### Composite PK (Junction table)

```csharp
builder.HasKey(x => new { x.TeamId, x.UserProfileId });
```

### Check Constraint (đặt ngay sau ToTable)

```csharp
builder.ToTable("match_participants");
builder.HasCheckConstraint("chk_participant_fk",
    "(type = 'Player' AND user_profile_id IS NOT NULL AND team_id IS NULL) OR " +
    "(type = 'TournamentTeam' AND team_id IS NOT NULL AND user_profile_id IS NULL)");
```

### Navigation 2 chiều vs 1 chiều

- `Match` có `ICollection<MatchParticipant>` + `MatchParticipant` có `Match` → **2 chiều (bidirectional)**
- Cấu hình **1 lần duy nhất** trong Fluent API dù khai báo navigation ở cả 2 bên
- Nếu muốn strict 1 chiều: bỏ nav property ở 1 bên, dùng `HasOne<Match>()` không truyền expression

### Enum lưu dạng string

```csharp
builder.Property(x => x.Role).HasConversion<string>().IsRequired();
```
Dễ đọc trong DBeaver, dễ debug. Không cần config PostgreSQL native enum type.

---

## 7. Migration — Incremental

```bash
dotnet ef migrations add <TênMigration>   # tạo migration
dotnet ef database update                  # apply lên DB
dotnet ef migrations list                  # xem trạng thái
dotnet ef migrations remove               # xóa migration cuối (chưa apply)
dotnet ef migrations script --idempotent  # xuất SQL review
```

> **Migrate incremental**: chỉ cần 3–4 entity + Config → migrate lần đầu.
> Sau đó bổ sung entity mới + Config → tạo migration mới → apply tiếp.
> EF compare code hiện tại vs snapshot cuối để tạo diff.

---

## 8. Nhóm entities cho migration lần đầu

Nhóm tối thiểu đủ để khởi động API:

| Entity | Namespace | Lý do |
|---|---|---|
| `User` | Identity | Entity gốc, được tham chiếu bởi hầu hết entity khác |
| `Token` | Identity | Phụ thuộc User (Cascade) |
| `UserProfile` | Community | Phụ thuộc User, cần cho profile + review |
| `Game` | Games | Entity trung tâm của domain |

→ Viết đủ 4 Config này → `migrations add InitialCreate` → `database update`

---

## 9. Verify kết nối DBeaver

Sau khi `database update`:
```sql
SELECT table_name FROM information_schema.tables
WHERE table_schema = 'public' ORDER BY table_name;
```
Thấy `games`, `tokens`, `user_profiles`, `users` → thành công.

---

## 10. API Demo — Sprint 1 Patterns

### File Upload / Download

- **Upload**: nhận `IFormFile` → xử lý in-memory hoặc lưu vào disk/cloud
- **Download**: trả về `FileStreamResult` hoặc `PhysicalFileResult`
- **Tách biệt**: upload endpoint và download endpoint riêng nhau

### Export Excel (không lưu file trên server)

Dùng **ClosedXML** hoặc **EPPlus**:
1. Load template Excel vào `MemoryStream`
2. Đổ data vào workbook in-memory
3. `workbook.SaveAs(memoryStream)` → không ghi ra disk
4. Trả về `FileStreamResult(memoryStream, "application/vnd.openxmlformats...")`

> **Tại sao KHÔNG lưu file trên server?**
> - Server stateless: file tạm trên disk tích lũy qua thời gian, cần cleanup phức tạp
> - Scale-out: nhiều instance server, file trên server A không đọc được từ server B
> - Memory stream nhanh hơn, không tốn I/O disk, không để lại artifact
> - Nếu cần lưu file (ảnh avatar, attachment): dùng object storage (S3, Azure Blob) — không bao giờ dùng local disk server
