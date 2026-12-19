using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class DomainConfiguration : IEntityTypeConfiguration<Domain>
{
    public void Configure(EntityTypeBuilder<Domain> builder)
    {
        builder.ToTable("domains");

        builder.Property(domain => domain.Name).UseCollation("case_insensitive");
        builder.HasIndex(domain => domain.Name).IsUnique();
        builder.Property(domain => domain.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(domain => domain.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(domain => domain.Id).HasColumnName("id");
        builder.Property(domain => domain.CreatedAt).HasColumnName("created_at");
        builder.Property(domain => domain.UpdatedAt).HasColumnName("updated_at");
        builder.Property(domain => domain.Name).HasColumnName("name");

        builder.HasData([
            new Domain { Id = 1, Name = "Computing, Data & AI" },
            new Domain { Id = 2, Name = "Physical Sciences & Engineering" },
            new Domain { Id = 3, Name = "Health, Medicine & Human Performance" },
            new Domain { Id = 4, Name = "Mathematics & Logic" },
            new Domain { Id = 5, Name = "Humanities, Philosophy & Culture" },
            new Domain { Id = 6, Name = "Social Sciences, Economics & Governance" },
            new Domain { Id = 7, Name = "Creative Arts & Design" },
            new Domain { Id = 8, Name = "Art + Tech" },
            new Domain { Id = 9, Name = "Education, Pedagogy" },
            new Domain { Id = 10, Name = "Entrepreneurship, Craft & Practical Innovation" },
            new Domain { Id = 11, Name = "Sport & Exercise Sciences" },
        ]);
    }
}
