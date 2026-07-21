using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Spielhub.Data;
using Spielhub.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsql => npgsql.MigrationsAssembly("Spielhub")
    )
    .UseSnakeCaseNamingConvention()
    .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
    .EnableSensitiveDataLogging()
);

builder.Services.AddControllers();

// CÁCH 1: Đăng ký tường minh từng cái (Normal Program.cs. Chỉ phù hợp dự án nhỏ, dưới 20 services.
// builder.Services.AddScoped<Spielhub.Services.Interfaces.Games.IGameService, Spielhub.Services.Implementations.Games.GameService>();
// builder.Services.AddScoped<IUserRepository, UserRepository>(); // (Nếu có Repo)


// CÁCH 2: Dùng Extension Method
// Gom nhóm đăng ký vào một file khác để giữ Program.cs ngắn gọn
// đặt tại thư mục Extensions/ServiceCollectionExtensions.cs (hoặc tách nhỏ extension hơn nữa theo domain)
// using Spielhub.Extensions;
// builder.Services.AddApplicationServices();


// CÁCH 3: Tự động quét (Auto-scanning giống hệt Spring Boot @Service)
// Yêu cầu phải chạy lệnh: dotnet add package Scrutor  để vài gói NuGet
// /*
builder.Services.Scan(scan => scan
    // Quét toàn bộ Assembly chứa file Program.cs
    .FromAssemblyOf<Program>()
        // Tìm tất cả các class nằm trong thư mục Implementations
        .AddClasses(classes => classes.InNamespaces("Spielhub.Services.Implementations"))
        // Tự động map Class với Interface tương ứng (VD: GameService -> IGameService)
        .AsImplementedInterfaces()
        // Đăng ký dưới dạng Scoped (Tương đương @Scope("request") hoặc @Service của Spring)
        .WithScopedLifetime()
);
// */


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // Vẽ UI Scalar
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
