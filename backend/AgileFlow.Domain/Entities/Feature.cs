namespace AgileFlow.Domain.Entities;

public class Feature
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public Guid EpicId { get; set; }
    public Epic Epic { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<UserStory> UserStories { get; set; } = new List<UserStory>();
}