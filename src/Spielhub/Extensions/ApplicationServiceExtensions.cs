using Spielhub.Repositories.Implementations;
using Spielhub.Repositories.Interfaces;

namespace Spielhub.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Generic Repository phai dang ki tay (Scrutor ko xu ly dc Open Generic)
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            // Scrutor tu dong quet Services + Specific Repositories
            services.Scan(scan => scan
                .FromAssemblyOf<Program>()
                .AddClasses(classes => classes.InNamespaces(
                    "Spielhub.Services.Implementations",
                    "Spielhub.Repositories.Implementations"
                ))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            );
            return services;
        }
    }
}

