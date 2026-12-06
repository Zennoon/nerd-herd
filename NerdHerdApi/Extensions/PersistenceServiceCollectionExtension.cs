using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NerdHerdApi.Data.DbContexts.Implementations;
using NerdHerdApi.Data.DbContexts.Interfaces;

namespace NerdHerdApi.Extensions;

public static class PersistenceServiceCollectionExtension
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var provider = configuration["Database:Provider"] ?? "Postgres";


        if (string.Equals(provider, "Postgres", StringComparison.OrdinalIgnoreCase))
        {
            var connectionString = configuration.GetConnectionString("Postgres")
                ?? throw new InvalidOperationException("Missing 'Postgres' connection string.");

            services.AddDbContext<PostgresNerdHerdDbContext>(options =>
                options.UseNpgsql(connectionString, o => o.UseVector())
            );
            services.AddScoped<INerdHerdDbContextBase>(sp =>
                sp.GetRequiredService<PostgresNerdHerdDbContext>()
            );
        }
        else if (string.Equals(provider, "InMemory", StringComparison.OrdinalIgnoreCase))
        {
            var databaseName = configuration["Database:InMemoryName"] ?? "NerdHerdInMemoryDb";

            services.AddDbContext<InMemoryNerdHerdDbContext>(options =>
                options.UseInMemoryDatabase(databaseName)
            );
            services.AddScoped<INerdHerdDbContextBase>(sp =>
                sp.GetRequiredService<InMemoryNerdHerdDbContext>()
            );
        }
        else
        {
            throw new NotSupportedException($"Unsupported database provider: '{provider}'.");
        }

        return services;
    }
}
