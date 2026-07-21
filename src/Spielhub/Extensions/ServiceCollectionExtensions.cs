using Spielhub.Services.Implementations.Files;
using Spielhub.Services.Implementations.Games;
using Spielhub.Services.Interfaces.Files;
using Spielhub.Services.Interfaces.Games;

namespace Spielhub.Extensions
{
    public static class ServiceCollectionExtensions
    {
        // Hàm extension mở rộng cho IServiceCollection
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // TẦNG REPOSITORY (Sẽ khai báo ở đây nếu triển khai Repository Pattern)
            // services.AddScoped<IGameRepository, GameRepository>();
            // services.AddScoped<IUserRepository, UserRepository>();

            // --- TẦNG SERVICE ---
            // Nhóm Games
            services.AddScoped<IGameService, GameService>();
            
            // Nhóm Identity
            // services.AddScoped<IUserService, UserService>();
            // services.AddScoped<ITokenService, TokenService>();

            // Nhóm Files
            services.AddScoped<IFileService, LocalFileService>();

            return services;
        }
    }
}
