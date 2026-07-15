# Database Design

## Database

PostgreSQL

---

## ORM

Entity Framework Core

Npgsql.EntityFrameworkCore.PostgreSQL

---

## Quy tắc thiết kế

- Chuẩn hóa tối thiểu 3NF.
- Ưu tiên khóa chính dạng UUID.
- Sử dụng Foreign Key cho toàn bộ quan hệ.
- Hạn chế Nullable không cần thiết.
- Không lưu dữ liệu trùng lặp.
- Không xử lý Business Logic trong Database.

---

## Quan hệ

- One-to-One
- One-to-Many
- Many-to-Many
- Composite Key (khi cần)

---

## Migration

Database được quản lý hoàn toàn bằng Entity Framework Core Migration.