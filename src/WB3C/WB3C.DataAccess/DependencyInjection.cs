using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WB3C.DataAccess.Context;

namespace WB3C.DataAccess
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccessServices(this IServiceCollection services, string? connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentNullException(nameof(connectionString));
            }
            // Register your services here
            return services
                .AddDbContextFactory<WB3CDbContext>(options => options.UseSqlServer(connectionString, options =>
                {
                    options.MigrationsHistoryTable("Migrations");
                }))
            ;
        }
    }
}
