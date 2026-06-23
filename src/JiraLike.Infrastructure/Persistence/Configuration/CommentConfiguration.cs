using JiraLike.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiraLike.Infrastructure.Persistence.Configuration;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(cm => cm.Id);
        
        builder.Property(cm => cm.TicketId).IsRequired();
        builder.Property(cm => cm.UserId).IsRequired();
        builder.Property(cm => cm.PreviousCommentId).IsRequired();
        builder.Property(cm => cm.Content).HasMaxLength(256).IsRequired();

        builder.HasIndex(cm => cm.TicketId);
        builder.HasIndex(cm => cm.UserId);
        builder.HasIndex(cm => cm.PreviousCommentId);
        builder.HasIndex(cm => cm.Content);
    }
}