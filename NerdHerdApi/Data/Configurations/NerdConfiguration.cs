using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class NerdConfiguration : IEntityTypeConfiguration<Nerd>
{
    public void Configure(EntityTypeBuilder<Nerd> builder)
    {
        builder.ToTable("nerds");

        builder.Property(nerd => nerd.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(nerd => nerd.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(nerd => nerd.CreatedAt).HasColumnName("created_at");
        builder.Property(nerd => nerd.UpdatedAt).HasColumnName("updated_at");
        builder.Property(nerd => nerd.Gender).HasColumnName("gender");
        builder.Property(nerd => nerd.UploadedAvatarUrl).HasColumnName("uploaded_avatar_url");
        builder.Property(nerd => nerd.DefaultAvatarName).HasColumnName("default_avatar_name");
        builder.Property(nerd => nerd.NSFWDisplay).HasColumnName("nsfw_display");
    }
}
