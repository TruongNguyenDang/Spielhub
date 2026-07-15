# Project Structure

```

SpielHub

├── Controllers

├── Services

│ ├── Interfaces

│ └── Implementations

├── Repositories

│ ├── Interfaces

│ └── Implementations

├── Models

├── DTOs

├── Data

├── Middleware

├── Exceptions

├── Configurations

├── Common

├── Enums

├── Extensions

├── Helpers

├── Validators

└── wwwroot

```

---

# Ý nghĩa

## Controllers

Định nghĩa các API Endpoint.

---

## Services

Xử lý nghiệp vụ.

---

## Repositories

Làm việc với Database.

---

## Models

Entity dùng với Entity Framework Core.

---

## DTOs

Model trao đổi dữ liệu giữa Client và API.

---

## Data

DbContext và cấu hình Entity.

---

## Middleware

Các Middleware dùng chung.

---

## Exceptions

Custom Exception.

Global Exception.

---

## Configurations

Đọc cấu hình từ appsettings.

Đăng ký Options Pattern.

---

## Common

Các hằng số, Base Entity, Common Model.

---

## Enums

Toàn bộ Enum của hệ thống.

---

## Extensions

Extension Method.

Đăng ký Dependency Injection.

---

## Helpers

Các hàm hỗ trợ.

---

## Validators

FluentValidation (Phase sau).

---

# Quy tắc

- Mỗi module có Controller riêng.
- Không tạo Service trong Controller bằng new.
- Repository chỉ thao tác dữ liệu.
- Không tham chiếu ngược giữa các Layer.