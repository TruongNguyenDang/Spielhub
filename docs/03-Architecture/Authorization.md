# Authorization

## Mục tiêu

Phân quyền truy cập API theo Role.

---

# Role

- Guest *(không cần token, chỉ được xem preview)*
- Player *(mặc định sau khi đăng ký)*
- Publisher *(quản lý game và tournament của chính mình)*
- System Administrator *(toàn quyền hệ thống)*

---

# Chính sách

Sử dụng Role-based Authorization cơ bản.

Các API quản trị yêu cầu quyền phù hợp:

- `[Authorize(Roles = "Publisher")]` — API tạo/sửa game, tournament
- `[Authorize(Roles = "Administrator")]` — API quản trị hệ thống
- `[Authorize]` — API cần đăng nhập (Player trở lên)
- `[AllowAnonymous]` — API công khai (xem game, leaderboard)

**Scoped Authorization (Publisher):**
Publisher chỉ được quản lý resource do chính mình tạo.
Enforce tại Service layer: kiểm tra `game.CreatedBy == currentUserId`.

---

# Phase triển khai

Sprint 3