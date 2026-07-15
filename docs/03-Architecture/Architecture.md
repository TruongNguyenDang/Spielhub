# Architecture

## Mục tiêu

SpielHub được xây dựng theo Layered Architecture nhằm tách biệt trách nhiệm giữa các thành phần, giúp dễ bảo trì, mở rộng và phù hợp với quá trình học ASP.NET Core Web API.

---

# Kiến trúc tổng thể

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

---

# Trách nhiệm từng Layer

## Controller

- Tiếp nhận HTTP Request
- Validate dữ liệu đầu vào
- Gọi Service
- Trả về HTTP Response

Không chứa Business Logic.

---

## Service

- Xử lý Business Logic
- Điều phối Repository
- Kiểm tra Business Rule
- Mapping Entity và DTO

---

## Repository

- Làm việc với Entity Framework Core
- Truy vấn dữ liệu
- Không chứa Business Logic

---

## Database

- Lưu trữ dữ liệu
- Được quản lý thông qua Entity Framework Core Migration

---

# Cross Cutting Concerns

Các thành phần dùng chung toàn hệ thống.

- Middleware
- Authentication
- Authorization
- Exception Handling
- Logging
- Validation
- File Storage

---

# Nguyên tắc

- Dependency Injection
- SOLID
- Async/Await
- RESTful API
- Clean Code (1 phần)
- Không truy cập Database trực tiếp từ Controller
- Không chứa Business Logic trong Repository