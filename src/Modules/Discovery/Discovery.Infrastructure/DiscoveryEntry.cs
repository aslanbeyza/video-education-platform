namespace Platform.Discovery.Infrastructure;

public sealed class DiscoveryEntry
{
    public Guid CourseId { get; set; }

    public string CourseName { get; set; } = "";

    public Guid CategoryId { get; set; }

    public string CategoryName { get; set; } = "";

    public DateTimeOffset PublishedAt { get; set; }

    public bool IsListed { get; set; }
}
