# Sprint Backlog

---

## Sprint 0 — Foundation ✅

- [x] Khởi tạo Solution + Web API
- [x] Thiết lập Git
- [x] Thiết lập Layered Architecture
- [x] Xây dựng tài liệu
- [x] Thiết kế Domain Model + ERD + Database (DBML)

---

## Sprint 1 — ASP.NET Core Foundation (Đang thực hiện)

> Mục tiêu: Dựng khung API chạy được, có DB kết nối thực tế với nhóm entities nhỏ.  
> API demo vẫn trả hardcode trước, phần CRUD thật sẽ nâng cấp ở Sprint 2.

### 1A. Entities & DB Init (chạy song song với Sprint 2 giai đoạn đầu)

- [x] Viết Entities + Enums (theo entity_guide)
- [x] Cài EF Core + Npgsql + NamingConventions
- [x] AppDbContext + kết nối PostgreSQL
- [x] Fluent API Configuration cho **nhóm User–Profile–Game** (xem mục bên dưới)
- [x] Migration lần đầu + verify DB trong DBeaver

> **Nhóm entities đủ để migrate lần đầu:**
> - `User`, `Token` (Identity)
> - `UserProfile` (Community — phụ thuộc User)
> - `Game` (Games — entity trung tâm nhiều feature)
>
> Viết đủ 4 entities này + Config tương ứng → migrate → có schema cơ bản để gọi API.

### 1B. API Foundation (thuần hardcode, chưa gọi DB)

- [x] BaseEntity + project structure
- [x] DTO (request/response) cho User + Game
- [x] Controller + Routing
- [x] Dependency Injection cơ bản
- [x] **Swagger** (OpenAPI, Scalar, JWT security definition)
- [ ] **Global Exception Middleware** (cài sớm, tránh debug khó về sau)
- [ ] ApiResponse wrapper (chuẩn hóa response)
- [x] Demo các pattern API (xem mục 1C)

### 1C. Demo API Patterns (hardcode data, không cần DB)

- [x] `GET /api/games` — list với filter + search (query param)
- [x] `GET /api/games?page=1&pageSize=10` — phân trang
- [x] `GET /api/games/{id}` — lấy theo ID (route param)
- [x] `POST /api/games` — tạo mới
- [x] `PUT /api/games/{id}` — cập nhật
- [x] `DELETE /api/games/{id}` — xóa
- [x] `POST /api/files/upload` — upload file (IFormFile)
- [x] `GET /api/files/{filename}` — download file (FileStreamResult)
- [x] `GET /api/games/export` — export list ra file Excel từ template, trả về stream (không lưu file trên server)

---

## Sprint 2 — EF Core + Repository (Nâng cấp Sprint 1)

> Mục tiêu: Thay hardcode bằng dữ liệu thật từ DB.

- [x] Repository Pattern (Generic + Specific)
- [x] CRUD Database thật (thay hardcode ở Sprint 1)
- [ ] Viết Config cho toàn bộ entities còn lại
- [x] Migration bổ sung (Follow, Presence, Tournament, Match, ...)
- [x] Fluent API nâng cao (HasCheckConstraint, SetNull, indexes)
- [ ] **Seed Data** (dữ liệu mẫu để test API)
- [ ] **ILogger** + request logging middleware

---

## Sprint 3 — Authentication

- [ ] Register
- [ ] Login
- [ ] JWT Access Token
- [ ] Refresh Token
- [ ] Authorization (Role-based)

---

## Sprint 4 — Community Features

- [ ] UserProfile CRUD
- [ ] Follow / Unfollow
- [ ] Presence Tracking (Online/Offline/InMatch)
- [ ] Notification

---

## Sprint 5 — Match & Ranking

- [ ] Match tạo + tham gia
- [ ] Match History
- [ ] Statistics (PlayerStatistic)
- [ ] Leaderboard

---

## Sprint 6 — Tournament

- [ ] Team + TeamMember
- [ ] Tournament tạo + quản lý
- [ ] TournamentRegistration
- [ ] Bracket / Match generation

---

## Sprint 7 — Advanced

- [ ] Pagination + Filtering chuẩn hóa toàn project
- [ ] Exception Handling đầy đủ
- [ ] Logging nâng cao

---

## Sprint 8 — Optimization & Real-time

- [ ] SignalR (Presence real-time)
- [ ] Background Service
- [ ] Redis (cache Leaderboard)
- [ ] Performance Optimization