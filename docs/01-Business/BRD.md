# Business Requirement Document (BRD)

# SpielHub

Version: 1.0 (Draft)

---

# 1. Mục tiêu

SpielHub là nền tảng quản lý hoạt động của người chơi trên nhiều trò chơi trực tuyến.

Hệ thống không xử lý gameplay mà tập trung quản lý dữ liệu xung quanh trò chơi như người chơi, trận đấu, bảng xếp hạng, giải đấu, thành tích và thống kê.

Mục tiêu của dự án là xây dựng một Backend sử dụng ASP.NET Core Web API nhằm học và thực hành các kỹ thuật phát triển phần mềm theo mô hình doanh nghiệp.

---

# 2. Phạm vi

## Bao gồm

- Authentication
- Authorization
- User & Player Profile
- Follow Player
- Online Presence
- Game Management
- Match Management
- Match History
- Leaderboard
- Statistics
- Achievement
- Tournament
- Team
- Game Review
- Notification
- Upload Avatar / Banner
- Export Excel

## Không bao gồm

- Gameplay
- Voice Chat
- Payment
- Marketplace
- Inventory
- Anti Cheat
- Streaming

---

# 3. Vai trò

- Guest
- Player
- Publisher
- System Administrator

---

## Guest

- Đăng ký
- Đăng nhập
- Xem Game
- Xem Leaderboard công khai

---

## Player

Sau khi đăng ký và đăng nhập, người dùng mặc định được cấp quyền Player.

Có thể:

- Cập nhật hồ sơ
- Upload Avatar / Banner
- Follow người chơi khác
- Xem Profile người chơi
- Tham gia Match
- Gửi kết quả trận đấu
- Xem Match History
- Xem Statistics
- Xem Achievement
- Đăng ký Tournament
- Đánh giá Game

---

## Publisher

Tương tự studio game. Quản lý dữ liệu của Game do chính mình tạo ra.

Có thể:

- Tạo và cập nhật Game
- Cấu hình Leaderboard
- Quản lý Achievement
- Tạo Tournament cho Game của mình
- Quản lý Tournament thuộc Game của mình (duyệt đăng ký, quản lý Bracket, xác nhận kết quả)

Không có quyền quản trị hệ thống.

Không được can thiệp vào Game hoặc Tournament của Publisher khác.

---

## System Administrator

Quản trị toàn bộ hệ thống.

---

# 4. Module

- Authentication
- User
- Community
- Game
- Match
- Leaderboard
- Statistics
- Tournament
- Achievement
- Notification
- File