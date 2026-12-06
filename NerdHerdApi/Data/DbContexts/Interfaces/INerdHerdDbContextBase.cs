using Microsoft.EntityFrameworkCore;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.DbContexts.Interfaces;

public abstract class INerdHerdDbContextBase(DbContextOptions options) : DbContext(options)
{
    public DbSet<Nerd> Nerds { get; set; }
    public DbSet<Herd> Herds { get; set; }
    public DbSet<HerdNerd> HerdNerds { get; set; }
    public DbSet<Insight> Insights { get; set; }
    public DbSet<InsightReaction> InsightReactions { get; set; }
    public DbSet<Note> Notes { get; set; }
    public DbSet<NoteReaction> NoteReactions { get; set; }
    public DbSet<Domain> Domains { get; set; }
    public DbSet<Field> Fields { get; set; }
    public DbSet<HerdField> HerdFields { get; set; }
    public DbSet<Topic> Topics { get; set; }
    public DbSet<InsightTopic> InsightTopics { get; set; }
    public DbSet<RolePromotion> RolePromotions { get; set; }
    public DbSet<RoleDemotion> RoleDemotions { get; set; }
    public DbSet<Ban> Bans { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(INerdHerdDbContextBase).Assembly);
    }

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default
    )
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries<IAuditable>();
        var now = DateTime.UtcNow;

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = now;
        }
    }
}
