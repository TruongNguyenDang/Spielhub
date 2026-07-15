# Database Design

## Database

PostgreSQL

---

## ORM

Entity Framework Core

Npgsql.EntityFrameworkCore.PostgreSQL

---

## Quy tắc thiết kế

- Chuẩn hóa tối thiểu 3NF.
- Khóa chính dạng `bigint` auto-increment (không dùng UUID).
- Sử dụng Foreign Key cho toàn bộ quan hệ.
- Timestamp dùng `timestamptz` (timestamp with time zone) trong PostgreSQL, map sang `DateTime` với `DateTimeKind.Utc` trong C#.
- Hạn chế Nullable không cần thiết. Các cột nullable phải có lý do rõ ràng và được comment trong ERD.
- Không lưu dữ liệu trùng lặp (leaderboard_entries không lưu lại stats đã có ở player_statistics).
- Không xử lý Business Logic trong Database (không dùng Trigger, Stored Procedure).

---

## Soft Delete

Áp dụng `deleted_at timestamptz` cho các bảng dữ liệu quan trọng cần giữ lịch sử:

| Bảng | Lý do |
|------|-------|
| `users` | Giữ lịch sử match, không mất dữ liệu player |
| `player_profiles` | Đồng bộ với users |
| `games` | Giữ lịch sử match và achievement |
| `teams` | Giữ lịch sử tournament |
| `tournaments` | Giữ lịch sử kết quả |
| `achievements` | Không xóa lịch sử đã unlock |

Hard delete chấp nhận cho: `follows`, `notifications`, `tokens`, `leaderboard_entries`, `player_achievements` (phục vụ test API).

---

## Quan hệ

- One-to-One: `users` → `player_profiles`, `users` → `presences`
- One-to-Many: `games` → `matches`, `leaderboards` → `leaderboard_entries`...
- Many-to-Many: `Player ↔ Team` (qua `team_members`), `Player ↔ Achievement` (qua `player_achievements`)
- Composite Key: `follows`, `team_members`, `player_achievements`
- Polymorphic Reference: `notifications.reference_type + reference_id` (không có FK — xem ERD)

---

## Delete Behavior

Khai báo rõ DeleteBehavior trong EF Core Fluent API:

| Behavior | Áp dụng khi |
|----------|------------|
| `Cascade` | Bảng con không có nghĩa nếu parent bị xóa. VD: tokens khi user bị xóa |
| `Restrict` | Không xóa parent khi còn child. VD: không xóa game khi còn match |
| `SetNull` | FK → null khi parent bị xóa. VD: presences.current_game_id khi game bị xóa |

---

## Leaderboard Strategy

**Redis Sorted Set + Write-Behind (Background Worker)**

```
Match kết thúc
    → Service cập nhật Redis Sorted Set (ZADD) ngay lập tức
    → Background Worker (IHostedService) batch sync định kỳ xuống PostgreSQL
    → leaderboard_entries.score và rank được cập nhật theo chu kỳ
```

Ưu điểm:
- Realtime ranking cho người chơi (không độ trễ).
- PostgreSQL không bị overload khi nhiều match kết thúc cùng lúc.

Áp dụng ở Sprint 8 (Redis + BackgroundService).

---

## Migration

Database được quản lý hoàn toàn bằng Entity Framework Core Migration.
Không tạo bảng tay trực tiếp trong PostgreSQL.