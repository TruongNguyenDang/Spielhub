# Swagger / OpenAPI / Scalar

## Mục tiêu

Thiết lập API Documentation chuẩn từ Sprint 1.

| Tool | Mô tả |
|------|-------|
| **OpenAPI** | Tiêu chuẩn spec (JSON/YAML) mô tả toàn bộ contract của API |
| **Scalar** | UI hiện đại đọc OpenAPI spec — **khuyến nghị cho .NET 9** |
| **Swagger UI** | UI truyền thống (Swashbuckle) — fallback nếu cần tương thích |

---

## Lựa chọn: Scalar (Khuyến nghị cho .NET 9)

**.NET 9** có sẵn `Microsoft.AspNetCore.OpenApi` built-in — không cần Swashbuckle.  
**Scalar** đọc `/openapi/v1.json` và render UI đẹp hơn, load nhanh hơn Swagger UI.

### NuGet Packages

```bash
dotnet add package Microsoft.AspNetCore.OpenApi
dotnet add package Scalar.AspNetCore
```

> `Microsoft.AspNetCore.OpenApi` thường đã có sẵn trong project template .NET 9 Web API.

---

## Setup Scalar (Program.cs)

### Bước 1 — Cơ bản (Sprint 1)

```csharp
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Đăng ký OpenAPI document generator (built-in .NET 9)
builder.Services.AddOpenApi();

var app = builder.Build();

// Chỉ bật trong Development
if (app.Environment.IsDevelopment())
{
    // Expose OpenAPI spec tại: /openapi/v1.json
    app.MapOpenApi();

    // Scalar UI tại: /scalar/v1
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("SpielHub API")
               .WithTheme(ScalarTheme.DeepSpace);
    });
}

app.MapControllers();
app.Run();
```

### Bước 2 — Thêm JWT (Sprint 3)

```csharp
builder.Services.AddOpenApi(options =>
{
    // Inject Bearer security scheme vào OpenAPI document
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes.Add("Bearer", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Nhập JWT access token. Format: Bearer {token}"
        });
        return Task.CompletedTask;
    });

    // Áp dụng security requirement cho toàn bộ endpoint
    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Id = "Bearer",
                        Type = ReferenceType.SecurityScheme
                    }
                },
                Array.Empty<string>()
            }
        });
        return Task.CompletedTask;
    });
});
```

Và cập nhật `MapScalarApiReference`:

```csharp
app.MapScalarApiReference(options =>
{
    options.WithTitle("SpielHub API")
           .WithTheme(ScalarTheme.DeepSpace)
           .WithPreferredSecurityScheme("Bearer"); // Tự điền Bearer khi test
});
```

---

## Khai báo Response Type trong Controller

Giúp Scalar/Swagger hiển thị đúng status code và schema trả về.

```csharp
/// <summary>Lấy danh sách game đang hoạt động.</summary>
[HttpGet]
[AllowAnonymous]
[ProducesResponseType(typeof(IEnumerable<GameResponse>), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public async Task<IActionResult> GetAllGames()
{
    var result = await _gameService.GetAllAsync();
    return Ok(result);
}

/// <summary>Lấy chi tiết 1 game theo slug.</summary>
[HttpGet("{slug}")]
[ProducesResponseType(typeof(GameResponse), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetBySlug(string slug)
{
    var result = await _gameService.GetBySlugAsync(slug);
    return Ok(result);
}
```

---

## Quy ước Routing

Tất cả Controller phải có route prefix `/api/v1/`:

```csharp
[ApiController]
[Route("api/v1/[controller]")]
public class GamesController : ControllerBase { }
```

Kết quả trong Scalar UI: endpoint nhóm theo tag Controller, rõ HTTP method.

---

## Truy cập Scalar UI

Sau khi chạy project:

| URL | Nội dung |
|-----|----------|
| `http://localhost:{port}/scalar/v1` | Scalar UI |
| `http://localhost:{port}/openapi/v1.json` | Raw OpenAPI JSON spec |

---

## Thay thế: Swagger UI (Swashbuckle)

Nếu muốn dùng Swashbuckle truyền thống thay Scalar:

```bash
dotnet add package Swashbuckle.AspNetCore
```

```csharp
// Thay AddOpenApi() bằng:
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "SpielHub API", Version = "v1" });

    // JWT Bearer
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// Thay MapOpenApi() + MapScalarApiReference() bằng:
app.UseSwagger();
app.UseSwaggerUI(o => o.RoutePrefix = string.Empty); // UI tại root /
```

---

## Checklist Setup (Sprint 1)

- [ ] Cài `Microsoft.AspNetCore.OpenApi` + `Scalar.AspNetCore`
- [ ] `builder.Services.AddOpenApi()` trong `Program.cs`
- [ ] `app.MapOpenApi()` và `app.MapScalarApiReference(...)` trong `Development` block
- [ ] Route prefix `/api/v1/` trên mọi Controller
- [ ] `[ProducesResponseType]` trên mọi action
- [ ] Kiểm tra Scalar UI chạy tại `/scalar/v1`
- [ ] Thêm JWT security scheme (Sprint 3)
