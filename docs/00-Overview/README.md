# SpielHub

## Giới thiệu

SpielHub là nền tảng quản lý hoạt động của người chơi và các trò chơi trực tuyến.

Hệ thống tập trung vào việc quản lý dữ liệu xung quanh game như người chơi, trận đấu, giải đấu, bảng xếp hạng và thống kê. SpielHub không phải Game Server và không xử lý gameplay.

Dự án được xây dựng nhằm học và thực hành Backend với ASP.NET Core Web API theo quy trình phát triển phần mềm gần với doanh nghiệp.

---

# Mục tiêu

- Học ASP.NET Core Web API
- Học Entity Framework Core
- Thực hành Layered Architecture
- Thiết kế RESTful API
- Áp dụng Repository Pattern
- Thực hành Dependency Injection
- Thiết kế Database chuẩn hóa
- Authentication & Authorization bằng JWT
- Logging, Middleware, Exception Handling
- Upload File, Export Excel
- SignalR và Background Service (Phase sau)

---

# Công nghệ

| Thành phần | Công nghệ |
|------------|-----------|
| Framework | .NET 9 |
| API | ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| IDE | Visual Studio / VS Code |
| API Test | Swagger |
| Database Tool | DBeaver |

---

# Kiến trúc

Dự án sử dụng Layered Architecture.

```
Client
↓
Controller
↓
Service
↓
Repository
↓
Entity Framework Core
↓
PostgreSQL
```

Các tính năng sẽ được triển khai theo từng Sprint, bắt đầu từ CRUD Hardcode đến các chức năng nâng cao.

---

# Tài liệu

Xem thư mục `docs` để biết:

- Business Requirement
- Functional Requirement
- Database Design
- Domain Model
- Architecture
- Roadmap

---

# Trạng thái

Hiện tại dự án đang ở giai đoạn thiết kế và xây dựng nền tảng.