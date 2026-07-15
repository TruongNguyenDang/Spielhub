# API Design

## Nguyên tắc

- RESTful API
- JSON
- Versioning: `/api/v1/`
- JWT Authentication
- Role-based Authorization
- Danh từ số nhiều cho resource: `/api/v1/games`, `/api/v1/matches`...

---

## Swagger / OpenAPI

API được document bằng Swagger từ Sprint 1.

Xem hướng dẫn setup tại: [Swagger.md](./Swagger.md)

---

## Modules & Endpoint Structure

| Module | Base Route | Ghi chú |
|--------|-----------|----------|
| Authentication | `/api/v1/auth` | Register, Login, Refresh, Logout |
| User | `/api/v1/users` | Profile, Avatar, Banner |
| Community | `/api/v1/follows`, `/api/v1/presences` | Follow, Presence |
| Game | `/api/v1/games` | CRUD Game, Review |
| Match | `/api/v1/matches` | Tạo Match, kết quả |
| Tournament | `/api/v1/tournaments` | Tạo, đăng ký, Bracket |
| Team | `/api/v1/teams` | CRUD Team, member |
| Leaderboard | `/api/v1/leaderboards` | Query rank |
| Statistics | `/api/v1/statistics` | Player stats |
| Achievement | `/api/v1/achievements` | Danh sách, unlock |
| Notification | `/api/v1/notifications` | Thông báo |
| File | `/api/v1/files` | Upload avatar, banner |

---

Chi tiết từng endpoint sẽ được bổ sung sau khi implement tung module.
Xem Swagger UI tại `http://localhost:{port}/` khi chạy Development.