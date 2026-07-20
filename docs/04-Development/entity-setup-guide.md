# Entity Setup Guide — Spielhub

Tài liệu tóm tắt quy tắc thiết kế và cài đặt Entities + EF Core Configuration.
Định nghĩa class đầy đủ xem trong `Entities/` — tài liệu này chỉ ghi notes quyết định.

---

## 1. Quy tắc chung

- **Không dùng Data Annotations** — toàn bộ mapping qua Fluent API trong `Data/Configurations/`
- Entities thuần C#, không phụ thuộc EF Core namespace
- `BaseEntity`: chỉ chứa `Id (long)`, `CreatedAt`, `UpdatedAt`
- `DeletedAt` thêm thủ công vào entity cần soft delete

---

## 2. Navigation Properties

Xem chi tiết: [`Entity-Navigation-Design.md`](../03-Architecture/Entity-Navigation-Design.md)

Tóm tắt 4 case:

| Case | Ký hiệu | Quy tắc |
|---|---|---|
| Composition (1-N, Cha sở hữu Con) | `A ◆──[1]──[*]── B` | A có `virtual ICollection<B>`, B có FK |
| Aggregation (1-N, Con tham chiếu Cha) | `A ──[1]──[*]──<> B` | B có `virtual A`, A không có collection |
| 1-1 | `A ──[1]──[1]── B` | Bên giữ FK có `virtual A`, bên kia có `virtual B` |
| Junction table (nhiều-nhiều) | N-N qua bảng trung gian | Chỉ FK, không có navigation object |

**Navigation phải có `virtual`** để EF Core Lazy Loading hoạt động.

---

## 3. Entities không kế thừa BaseEntity

| Entity | Lý do |
|---|---|
| `Follow` | Composite PK (`FollowerId + FollowingId`) |
| `TeamMember` | Composite PK (`TeamId + UserProfileId`) |
| `PlayerAchievement` | Composite PK (`UserProfileId + AchievementId`) |
| `LeaderboardEntry` | Không có `CreatedAt`, chỉ có `UpdatedAt` |
| `PlayerStatistic` | Không có `CreatedAt`, aggregate từ Match results |

---

## 4. Namespace — Tránh conflict CS0118

Namespace phải dùng **số nhiều** để tránh trùng tên class:

| ❌ Sẽ gây CS0118 | ✅ Dùng thay thế |
|---|---|
| `Spielhub.Entities.Game` | `Spielhub.Entities.Games` |
| `Spielhub.Entities.Tournament` | `Spielhub.Entities.Tournaments` |
| `Spielhub.Entities.Match` | `Spielhub.Entities.Matches` |
| `Spielhub.Entities.Ranking` | `Spielhub.Entities.Rankings` |

`Identity`, `Community` không bị conflict — giữ nguyên.

---

## 5. Enum conventions

- Lưu dạng **string** trong DB: `.HasConversion<string>()` — dễ đọc, không cần config native Postgres enum
- Enum file đặt trong `Enums/`, mỗi file 1 enum

---

## 6. MatchParticipant — thiết kế polymorphic

Phân biệt 2 loại tham chiếu:
- `Type = Player` → `UserProfileId` có giá trị, `TeamId = null` + có `MatchGroupIndex` + có `Role`
- `Type = TournamentTeam` → `TeamId` có giá trị, `UserProfileId = null`, `Role = null`, `MatchGroupIndex = null`

`MatchGroupIndex` dùng cho match kiểu team-in-game (VD Valorant: `1 = Attacker`, `2 = Defender`), không áp dụng cho tournament.

Check constraint bảo đảm tính toàn vẹn → cấu hình trong `MatchParticipantConfig.cs`.

---

## 7. GameReview — UserProfile vs User

`GameReview` dùng `UserProfileId` (không phải `UserId`) vì review là nội dung public-facing, cần gắn với profile hiển thị của người dùng.

`Game.CreatedBy` và `Tournament.CreatedBy` vẫn dùng `UserId` vì đây là quyền Publisher — auth-level.
