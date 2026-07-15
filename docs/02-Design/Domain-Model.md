# Domain Model

## Mục tiêu

Mô tả các đối tượng nghiệp vụ chính của hệ thống và mối quan hệ ở mức khái niệm.

Domain Model không mô tả Database hay cách triển khai bằng Entity Framework Core.

---

# Core Domains

## Identity

Quản lý tài khoản và phân quyền.

- User
- Role
- Token *(lưu cả Access Token và Refresh Token theo session)*

---

## Community

Quản lý hồ sơ và kết nối giữa người chơi.

- PlayerProfile
- Follow *(Twitter-style: follow tức thì, bạn bè = 2 chiều)*
- Notification
- Presence

---

## Game

Quản lý thông tin trò chơi.

- Game *(sở hữu bởi Publisher, có SecretApiKey cho game client)*
- GameReview
- Achievement *(hỗ trợ Direct Unlock và Progressive Stat)*
- PlayerStatValue *(key-value store tích lũy cho Achievement)*

---

## Match

Quản lý kết quả trận đấu.

- Match
- MatchParticipant
- MatchResult *(nhúng trong MatchParticipant: score, ranking, result)*

---

## Tournament

Quản lý giải đấu.

- Tournament *(tạo bởi Publisher sở hữu Game)*
- Team *(gắn với 1 Game cụ thể)*
- TeamMember
- TournamentRegistration

---

## Ranking

Quản lý bảng xếp hạng.

- Leaderboard
- LeaderboardEntry *(chỉ lưu score và rank — không duplicate stats)*

---

## Statistics

Quản lý dữ liệu thống kê.

- PlayerStatistic *(aggregate stats theo từng Game: wins, losses, play_time...)*

---

# Quan hệ chính

```
User 1 --- 1 PlayerProfile

User 1 --- n Token

PlayerProfile n --- n PlayerProfile  (qua Follow)

PlayerProfile 1 --- n MatchParticipant

Game 1 --- n Match

Game 1 --- n Achievement

Achievement 1 --- n PlayerStatValue  (qua target_stat_key)

Game 1 --- n Tournament  (tạo bởi Publisher sở hữu Game)

Tournament 1 --- n TournamentRegistration

Tournament 1 --- n Match

Team n --- n PlayerProfile  (qua TeamMember)

Team 1 --- n TournamentRegistration

Leaderboard 1 --- n LeaderboardEntry

PlayerProfile 1 --- n PlayerStatistic  (mỗi game 1 bản ghi)

PlayerProfile 1 --- n PlayerStatValue  (mỗi stat_key trong game 1 bản ghi)
```

---

# Ghi chú

- Gameplay nằm ngoài phạm vi hệ thống.
- Match chỉ lưu kết quả cuối.
- Leaderboard được sinh từ Match Result. Dữ liệu realtime dùng Redis Sorted Set, đồng bộ DB qua Background Worker (Write-Behind pattern).
- Statistics được tổng hợp từ Match History. Thống kê toàn hệ thống tính tổng tại application layer.
- Achievement được cấp dựa trên PlayerStatValue (Progressive) hoặc gọi API trực tiếp (Direct Unlock). Xem Achievement-Technical.md.
- Bạn bè không có entity riêng: tính tại application layer khi 2 người Follow nhau.
- Publisher quản lý Game và Tournament của chính mình (Tournament Manager đã gộp vào Publisher).