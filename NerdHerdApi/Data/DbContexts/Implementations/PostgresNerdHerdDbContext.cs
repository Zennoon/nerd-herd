using Microsoft.EntityFrameworkCore;
using NerdHerdApi.Data.DbContexts.Interfaces;

namespace NerdHerdApi.Data.DbContexts.Implementations;

public class PostgresNerdHerdDbContext(DbContextOptions<PostgresNerdHerdDbContext> options)
    : INerdHerdDbContextBase(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("vector");
        modelBuilder.HasCollation("case_insensitive",  locale: "en-u-ks-primary", provider: "icu", deterministic: false);

        base.OnModelCreating(modelBuilder);
    }
}
