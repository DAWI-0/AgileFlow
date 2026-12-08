namespace AgileFlow.Domain.Entities;

public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public Guid CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();

    public ICollection<Epic> Epics { get; set; } = new List<Epic>();

    public ICollection<UserStory> UserStories { get; set; } = new List<UserStory>();

    public ICollection<Sprint> Sprints { get; set; } = new List<Sprint>();

    public ICollection<Message> Messages { get; set; } = new List<Message>();

    public ICollection<WorkItem> WorkItems { get; set; } = new List<WorkItem>();
}