# Business Rules

## Authentication

- Email là định danh đăng nhập.
- Email không được thay đổi sau khi đăng ký.
- Người dùng mới mặc định có Role là Player.

---

## Community

- Hệ thống chỉ lưu quan hệ Follow.
- Follow là tức thì, không cần dúyệt (Twitter-style).
- Hai người Follow lẫn nhau được xác định là bạn bè tại application layer. Không lưu trạng thái friend riêng.
- Chỉ bạn bè mới có thể mời nhau vào Match hoặc Team.

---

## Game

- Mỗi Game có một quy tắc tính điểm riêng.
- Leaderboard được tính theo từng Game.

---

## Match

- Một Match có thể có một hoặc nhiều Participant.
- Match chơi đơn chỉ có một Player.
- Match đối kháng có nhiều Player hoặc Team.
- Hệ thống chỉ lưu kết quả cuối cùng của Match.

---

## Tournament

- Tournament chỉ áp dụng cho Game hỗ trợ thi đấu.
- Mỗi Tournament thuộc đúng một Game.
- Người chơi chỉ được thuộc một Team trong cùng một Game.
- Người chơi có thể thuộc nhiều Team của các Game khác nhau.
- Team chỉ dùng để đăng ký Tournament, không đại diện cho mọi Match.
- Publisher sở hữu Game mới được tạo Tournament cho Game đó.

---

## Leaderboard

- Có Leaderboard toàn hệ thống.
- Có Leaderboard theo Game.
- Có Leaderboard theo Tournament.
- Quy tắc xếp hạng phụ thuộc từng Game.

---

## Achievement

- Achievement được cấp dựa trên dữ liệu Match và Statistics.
- Việc tính Achievement có thể chạy nền.

---

## Statistics

- Thống kê được tổng hợp từ Match History.
- Không lưu chi tiết gameplay.