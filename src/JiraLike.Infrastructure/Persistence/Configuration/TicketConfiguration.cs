using JiraLike.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiraLike.Infrastructure.Persistence.Configuration;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Title).HasMaxLength(256).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(256).IsRequired();
        builder.Property(c => c.PriorityLevel).IsRequired();
        builder.Property(c => c.Status).IsRequired();
        builder.Property(c => c.ProjectId).IsRequired();
        builder.Property(c => c.AssignedUserId).IsRequired();
        builder.Property(c => c.AuthorId).IsRequired();

        builder.HasIndex(c => c.Title).IsUnique();
        builder.HasIndex(c => c.Description);
        builder.HasIndex(c => c.PriorityLevel);
        builder.HasIndex(c => c.Status);
        builder.HasIndex(c => c.ProjectId);
        builder.HasIndex(c => c.AssignedUserId);
        builder.HasIndex(c => c.AuthorId);
    }
}