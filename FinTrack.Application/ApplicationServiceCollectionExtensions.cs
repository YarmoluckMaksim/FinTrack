using FinTrack.Application.Auth;
using FinTrack.Application.Database;
using FinTrack.Data;
using Microsoft.Extensions.DependencyInjection;

namespace FinTrack.Application
{
    // Registrace aplikační vrstvy (včetně datové) do DI
    public static class ApplicationServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, string connectionString)
        {
            services.AddData(connectionString);
            services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IAuthService, AuthService>();
            return services;
        }

        // Inicializace databáze v samostatném scope
        public static IServiceProvider InitializeDatabase(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>().Initialize();
            return serviceProvider;
        }
    }
}
