
using AgileFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgileFlow.Infrastructure.Persistence.Configurations;

public class WorkItemConfiguration : IEntityTypeConfiguration<WorkItem>
{
    public void Configure(EntityTypeBuilder<WorkItem> builder)
    {
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(w => w.Description)
            .HasMaxLength(2000);

        builder.Property(w => w.Type)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(w => w.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(w => w.Priority)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(w => w.CreatedAt)
            .IsRequired();

        builder.HasOne(w => w.Project)
            .WithMany(p => p.WorkItems)
            .HasForeignKey(w => w.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(w => w.UserStory)
            .WithMany(us => us.WorkItems)
            .HasForeignKey(w => w.UserStoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(w => w.AssignedTo)
            .WithMany(u => u.AssignedWorkItems)
            .HasForeignKey(w => w.AssignedToId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
