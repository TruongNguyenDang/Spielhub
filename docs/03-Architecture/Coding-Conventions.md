# Coding Conventions

## Naming

- PascalCase cho Class, Method, Property.
- camelCase cho biến cục bộ.
- Interface bắt đầu bằng I.
- Async Method kết thúc bằng Async.

---

# DTO

- `Create{Entity}Request` — tạo mới
- `Update{Entity}Request` — cập nhật
- `{Entity}Response` — trả về 1 object
- `{Entity}ListResponse` — trả về danh sách (có thể bọc thêm pagination)
- Không expose Entity trực tiếp ra Controller. Luôn dùng DTO.

---

# Entity

- Mỗi Entity một file.
- Sử dụng kiểu `long` (bigint) làm Primary Key (auto-increment). Không dùng UUID.
- Mọi Entity kế thừa từ `BaseEntity` hoặc `SoftDeletableEntity`.
- Timestamp dùng `DateTime` với `DateTimeKind.Utc` (map sang `timestamptz` trong PostgreSQL).

## BaseEntity

Mọi Entity đều kế thừa:

```csharp
public abstract class BaseEntity
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
```

## SoftDeletableEntity

Entity có soft delete kế thừa thêm:

```csharp
public abstract class SoftDeletableEntity : BaseEntity
{
    public DateTime? DeletedAt { get; set; }
}
```

Soft delete áp dụng cho: `User`, `PlayerProfile`, `Game`, `Team`, `Tournament`, `Achievement`.

---

# API

- RESTful.
- Danh từ số nhiều.

Ví dụ:

/api/users

/api/games

/api/matches

---

# Git

Branch

- feature/*
- docs/*
- refactor/*
- fix/*

Commit

- feat
- fix
- docs
- refactor
- chore