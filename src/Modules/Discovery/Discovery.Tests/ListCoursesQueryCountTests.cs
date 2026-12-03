using Microsoft.Extensions.DependencyInjection;
using Platform.Discovery.Infrastructure;

namespace Platform.Discovery.Tests;

[Collection("discovery")]
public sealed class ListCoursesQueryCountTests
{
    private readonly DiscoveryApiFactory _factory;

    public ListCoursesQueryCountTests(DiscoveryApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task List_WhenManyRows_IssuesTwoQueries()
    {
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DiscoveryDbContext>();
            db.Entries.RemoveRange(db.Entries);
            var categoryId = Guid.NewGuid();
            db.Entries.AddRange(Enumerable.Range(1, 25).Select(index => new DiscoveryEntry
            {
                CourseId = Guid.NewGuid(),
                CourseName = $"kurs-{index}",
                CategoryId = categoryId,
                CategoryName = "Yazılım",
                PublishedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).AddHours(index),
                IsListed = true
            }));
            await db.SaveChangesAsync();
        }

        _factory.Queries.Reset();
        var response = await _factory.CreateClient().GetAsync("/api/discovery/courses?pageSize=20");
        response.EnsureSuccessStatusCode();

        Assert.Equal(2, _factory.Queries.Count);
    }
}
