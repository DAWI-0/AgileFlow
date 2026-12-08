
using AgileFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using AgileFlow.Infrastructure.Persistence.Configurations;

namespace AgileFlow.Infrastructure.Persistence;

public class AgileFlowDbContext : DbContext
{
    public AgileFlowDbContext(DbContextOptions<AgileFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<Epic> Epics => Set<Epic>();
    public DbSet<Feature> Features => Set<Feature>();
    public DbSet<UserStory> UserStories => Set<UserStory>();
    public DbSet<Sprint> Sprints => Set<Sprint>();
    public DbSet<WorkItem> WorkItems => Set<WorkItem>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new SprintConfiguration());
        modelBuilder.ApplyConfiguration(new WorkItemConfiguration());

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();

            entity.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).HasConversion<string>();
        });

        // Project
        modelBuilder.Entity<Project>(entity =>
{
    entity.HasKey(p => p.Id);

    entity.Property(p => p.Name)
        .IsRequired()
        .HasMaxLength(200);

    entity.HasOne(p => p.CreatedBy)
        .WithMany()
        .HasForeignKey(p => p.CreatedById)
        .OnDelete(DeleteBehavior.Restrict);
});

        // ProjectMember
        modelBuilder.Entity<ProjectMember>(entity =>
        {
            entity.HasIndex(pm => new { pm.ProjectId, pm.UserId })
                .IsUnique();

            entity.Property(pm => pm.Role)
                .HasConversion<string>()
                .IsRequired();

            entity.HasOne(pm => pm.Project)
                .WithMany(p => p.Members)
                .HasForeignKey(pm => pm.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(pm => pm.User)
                .WithMany(u => u.ProjectMemberships)
                .HasForeignKey(pm => pm.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Epic
        modelBuilder.Entity<Epic>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasOne(e => e.Project)
                .WithMany(p => p.Epics)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Feature
        modelBuilder.Entity<Feature>(entity =>
        {
            entity.HasKey(f => f.Id);

            entity.Property(f => f.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasOne(f => f.Epic)
                .WithMany(e => e.Features)
                .HasForeignKey(f => f.EpicId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UserStory
        modelBuilder.Entity<UserStory>(entity =>
        {
            entity.HasKey(us => us.Id);

            entity.Property(us => us.Title)
                .IsRequired()
                .HasMaxLength(300);

            entity.Property(us => us.Status)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(us => us.Priority)
                .HasConversion<string>()
                .IsRequired();

            entity.HasOne(us => us.Project)
                .WithMany(p => p.UserStories)
                .HasForeignKey(us => us.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(us => us.Feature)
                .WithMany(f => f.UserStories)
                .HasForeignKey(us => us.FeatureId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(us => us.Sprint)
                .WithMany(s => s.UserStories)
                .HasForeignKey(us => us.SprintId)
                .OnDelete(DeleteBehavior.SetNull);
        });


        // Sprint
modelBuilder.Entity<Sprint>(entity =>
{
    entity.HasKey(s => s.Id);

    entity.Property(s => s.Name)
        .IsRequired()
        .HasMaxLength(200);

    entity.Property(s => s.Status)
        .HasConversion<string>()
        .IsRequired();

    entity.HasOne(s => s.Project)
        .WithMany(p => p.Sprints)
        .HasForeignKey(s => s.ProjectId)
        .OnDelete(DeleteBehavior.Cascade);
});


        // WorkItem
        


        // Message
        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasOne(m => m.Project)
                .WithMany(p => p.Messages)
                .HasForeignKey(m => m.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.Sender)
                .WithMany(u => u.Messages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
