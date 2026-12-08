using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FinTrack.Data
{
    // Registrace datové vrstvy do DI
    public static class DataServiceCollectionExtensions
    {
        public static IServiceCollection AddData(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<FinTrackDbContext>(options => options.UseSqlite(connectionString));
            services.AddScoped<IDataInitializer, DataInitializer>();
            return services;
        }
    }
}
