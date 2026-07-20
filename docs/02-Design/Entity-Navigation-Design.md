# Thiết kế Navigation Property — Quy tắc và Áp dụng

Tài liệu này định nghĩa 4 trường hợp quan hệ 1-N chính và ánh xạ từng quan hệ trong hệ thống vào đúng trường hợp tương ứng.

> `virtual` trên navigation property là bắt buộc để EF Core proxy có thể override và trigger lazy loading.

---

## 4 trường hợp quan hệ 1-N

```
◆ = Composition (thoi đen): bên bị chứa không tồn tại nếu mất bên chứa → Cascade delete
◇ = Aggregation (thoi trắng): bên bị chứa vẫn tồn tại độc lập → Restrict / SetNull
[ ] = multiplicity: [1] hoặc [*] hoặc [0..1] hoặc [1..*]
```

| # | Ký hiệu UML | Bên chứa | Navigation | EF DeleteBehavior |
|---|---|---|---|---|
| **1** | `A ◆─[1]────[*]─ B` | A (bên ít) chứa nhiều B | A: `ICollection<B>` / B: FK only | **Cascade** |
| **2** | `A ◇─[1]────[*]─ B` | A (bên ít) lỏng lẻo chứa nhiều B | A: `ICollection<B>` / B: FK only | **Restrict / SetNull** |
| **3** | `A ─[1]────[*]─◇ B` | B (bên nhiều) mỗi cái tham chiếu 1 A | A: không có collection / B: `virtual A A` | **Restrict / SetNull** |
| **4** | `A ─[1]────[*]─ B` | Không bên nào chứa (association thuần) | FK only — không có navigation object | Bất kỳ |

**Đọc ký hiệu:** Diamond ở bên nào → bên đó là bên chứa → navigation từ bên chứa sang bên bị chứa.

**Lưu ý:**
- Junction table (N-N đã tách): không navigation, chỉ FK.
- Quan hệ 1-1: Dependent có `long PrincipalId` + `virtual Principal`, Principal có `virtual Dependent?`.
- "Cha/con" chỉ là cách gọi thuận miệng — thuật ngữ đúng là **quan hệ chứa đựng** (containment), không phải kế thừa.

---

## Ánh xạ toàn bộ quan hệ trong Spielhub

### Domain: Identity

| Quan hệ | Ký hiệu | Case | Navigation cần thêm |
|---|---|---|---|
| `users` ─ `tokens` | `User ◆─[1]──[*]─ Token` | 1 | `User`: `ICollection<Token>` / `Token`: FK only |
| `users` ─ `user_profiles` | 1-1 Composition | 1-1 | `User`: `virtual UserProfile? Profile` / `UserProfile`: `long UserId` + `virtual User User` |

### Domain: Community

| Quan hệ | Ký hiệu | Case | Navigation cần thêm |
|---|---|---|---|
| `users` ─ `notifications` | `User ─[1]──[*]─◇ Notification` | 3 | `User`: không có collection / `Notification`: `virtual User User` |
| `users` ─ `presences` | 1-1 Aggregation | 1-1 | `User`: không có navigation / `Presence`: `long UserId` + `virtual User? User` |
| `user_profiles` ─ `follows` (follower) | `UserProfile ─[1]──[*]─◇ Follow` | 3 | `Follow`: `virtual UserProfile Follower` |
| `user_profiles` ─ `follows` (following) | `UserProfile ─[1]──[*]─◇ Follow` | 3 | `Follow`: `virtual UserProfile Following` |

### Domain: Game

| Quan hệ | Ký hiệu | Case | Navigation cần thêm |
|---|---|---|---|
| `games` ─ `achievements` | `Game ─[1]──[*]─◇ Achievement` | 3 | `Achievement`: `virtual Game Game` / `Game`: không có collection |
| `games` ─ `game_reviews` | `Game ─[1]──[*]─◇ GameReview` | 3 | `GameReview`: `virtual Game Game` + `virtual User User` |
| `games` ─ `player_stat_values` | `Game ─[1]──[*]─◇ PlayerStatValue` | 3 | `PlayerStatValue`: `virtual Game Game` |
| `users` ─ `games` (created_by) | `User ─[1]──[*]─◇ Game` | 3 | `Game`: `virtual User CreatedBy` / `User`: không có collection |
| `achievements` ─ `player_achievements` | Junction table | Junction | FK only — không navigation |
| `user_profiles` ─ `player_achievements` | Junction table | Junction | FK only — không navigation |
| `user_profiles` ─ `player_stat_values` | `UserProfile ─[1]──[*]─◇ PlayerStatValue` | 3 | `PlayerStatValue`: `virtual UserProfile UserProfile` |

### Domain: Tournament

| Quan hệ | Ký hiệu | Case | Navigation cần thêm |
|---|---|---|---|
| `games` ─ `teams` | `Game ─[1]──[*]─◇ Team` | 3 | `Team`: `virtual Game Game` / `Game`: không có collection |
| `teams` ─ `team_members` | `Team ◆─[1]──[*]─ TeamMember` | 1 | `Team`: `ICollection<TeamMember>` / `TeamMember`: FK only |
| `user_profiles` ─ `team_members` | Junction table | Junction | FK only — không navigation |
| `games` ─ `tournaments` | `Game ─[1]──[*]─◇ Tournament` | 3 | `Tournament`: `virtual Game Game` |
| `users` ─ `tournaments` (created_by) | `User ─[1]──[*]─◇ Tournament` | 3 | `Tournament`: `virtual User CreatedBy` |
| `tournaments` ─ `tournament_registrations` | `Tournament ─[1]──[*]─◇ TournamentRegistration` | 3 | `TournamentRegistration`: `virtual Tournament Tournament` |
| `teams` ─ `tournament_registrations` | `Team ─[1]──[*]─◇ TournamentRegistration` | 3 | `TournamentRegistration`: `virtual Team Team` |
| `users` ─ `tournament_registrations` (reviewed_by) | `User ─[0..1]──[*]─◇ TournamentRegistration` | 3 | `TournamentRegistration`: `virtual User? ReviewedByUser` |

### Domain: Match

| Quan hệ | Ký hiệu | Case | Navigation cần thêm |
|---|---|---|---|
| `games` ─ `matches` | `Game ─[1]──[*]─◇ Match` | 3 | `Match`: `virtual Game Game` |
| `tournaments` ─ `matches` | `Tournament ─[0..1]──[*]─◇ Match` | 3 (nullable) | `Match`: `virtual Tournament? Tournament` |
| `users` ─ `matches` (created_by) | `User ─[1]──[*]─◇ Match` | 3 | `Match`: `virtual User CreatedBy` |
| `matches` ─ `match_participants` | `Match ◆─[1]──[*]─ MatchParticipant` | 1 | `Match`: `ICollection<MatchParticipant>` / `MatchParticipant`: `virtual Match Match` |
| `user_profiles` ─ `match_participants` | `UserProfile ─[0..1]──[*]─◇ MatchParticipant` | 3 (nullable) | `MatchParticipant`: `virtual UserProfile? UserProfile` |
| `teams` ─ `match_participants` | `Team ─[0..1]──[*]─◇ MatchParticipant` | 3 (nullable) | `MatchParticipant`: `virtual Team? Team` |

### Domain: Leaderboard

| Quan hệ | Ký hiệu | Case | Navigation cần thêm |
|---|---|---|---|
| `games` ─ `leaderboards` | `Game ─[0..1]──[*]─◇ Leaderboard` | 3 (nullable) | `Leaderboard`: `virtual Game? Game` |
| `tournaments` ─ `leaderboards` | `Tournament ─[0..1]──[*]─◇ Leaderboard` | 3 (nullable) | `Leaderboard`: `virtual Tournament? Tournament` |
| `leaderboards` ─ `leaderboard_entries` | `Leaderboard ◆─[1]──[*]─ LeaderboardEntry` | 1 | `Leaderboard`: `ICollection<LeaderboardEntry>` / `LeaderboardEntry`: `virtual Leaderboard Leaderboard` |
| `user_profiles` ─ `leaderboard_entries` | `UserProfile ─[1]──[*]─◇ LeaderboardEntry` | 3 | `LeaderboardEntry`: `virtual UserProfile UserProfile` |
| `user_profiles` ─ `player_statistics` | `UserProfile ─[1]──[*]─◇ PlayerStatistic` | 3 | `PlayerStatistic`: `virtual UserProfile UserProfile` |
| `games` ─ `player_statistics` | `Game ─[1]──[*]─◇ PlayerStatistic` | 3 | `PlayerStatistic`: `virtual Game Game` |

### Presence (cross-domain)

| Quan hệ | Ký hiệu | Case | Navigation cần thêm |
|---|---|---|---|
| `games` ─ `presences` (current_game_id) | `Game ─[0..1]──[*]─◇ Presence` | 3 (nullable) | `Presence`: `virtual Game? CurrentGame` |
