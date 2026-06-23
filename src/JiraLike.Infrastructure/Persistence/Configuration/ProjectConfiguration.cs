using JiraLike.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiraLike.Infrastructure.Persistence.Configuration;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.Title).HasMaxLength(256).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(256).IsRequired();
        builder.Property(p => p.DueDate).IsRequired();
        builder.Property(p => p.Status).IsRequired();
        builder.Property(p => p.ClientId).IsRequired();

        builder.HasIndex(p => p.Title).IsUnique();
        builder.HasIndex(p => p.Description);
        builder.HasIndex(p => p.DueDate);
        builder.HasIndex(p => p.Status);
        builder.HasIndex(p => p.ClientId);
    }
}