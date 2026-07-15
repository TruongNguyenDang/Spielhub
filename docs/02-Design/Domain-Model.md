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
- RefreshToken (hoặc token: Access token và Refresh token)

---

## Community

Quản lý hồ sơ và kết nối giữa người chơi.

- PlayerProfile
- Follow
- Notification
- Presence

---

## Game

Quản lý thông tin trò chơi.

- Game
- GameReview
- Achievement

---

## Match

Quản lý kết quả trận đấu.

- Match
- MatchParticipant
- MatchResult

---

## Tournament

Quản lý giải đấu.

- Tournament
- Team
- TeamMember
- TournamentRegistration

---

## Ranking

Quản lý bảng xếp hạng.

- Leaderboard
- LeaderboardEntry

---

## Statistics

Quản lý dữ liệu thống kê.

- PlayerStatistic

# Quan hệ chính

User 1 --- 1 PlayerProfile

User 1 --- n Token

PlayerProfile 1 --- n Follow

PlayerProfile 1 --- n MatchParticipant

Game 1 --- n Match

Game 1 --- n Achievement

Game 1 --- n Tournament

Tournament 1 --- n TournamentRegistration

Tournament 1 --- n Match

Team n --- n PlayerProfile

Leaderboard 1 --- n LeaderboardEntry

# Ghi chú

- Gameplay nằm ngoài phạm vi hệ thống.
- Match chỉ lưu kết quả cuối.
- Leaderboard được sinh từ Match Result. (tất cả chuyển về database phải đạt chuẩn 3NF để tránh việc ko nhất quản các dữ liệu có thể suy biến từ trường dữ liệu khác. Trừ case phải lưu dạng giá trị chốt tại 1 thời điểm)
- Statistics được tổng hợp từ Match History.
- Achievement được cấp dựa trên Statistics hoặc Match.