# Setup Environment

## Mục tiêu

Thiết lập môi trường phát triển thống nhất cho dự án SpielHub.

---

# Công nghệ

| Thành phần | Công nghệ |
|------------|-----------|
| Framework | .NET 9 |
| Language | C# |
| API | ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| IDE | Visual Studio 2022 / VS Code |
| Database Tool | DBeaver |
| Version Control | Git + GitHub |

---

# Package dự kiến

- Microsoft.EntityFrameworkCore
- Npgsql.EntityFrameworkCore.PostgreSQL
- Microsoft.EntityFrameworkCore.Design
- Microsoft.EntityFrameworkCore.Tools

Phase sau:

- Microsoft.AspNetCore.Authentication.JwtBearer
- FluentValidation
- Serilog
- ClosedXML
- SignalR
- StackExchange.Redis

---

# Development Workflow

1. Pull nhánh main mới nhất.
2. Tạo branch mới.
3. Thực hiện Feature hoặc Documentation.
4. Commit theo Conventional Commit.
5. Push branch.
6. Tạo Pull Request.
7. Merge vào main.

---

# Quy ước Git

Branch

- feature/*
- docs/*
- fix/*
- refactor/*
- chore/*

Commit

- feat:
- fix:
- docs:
- refactor:
- chore: