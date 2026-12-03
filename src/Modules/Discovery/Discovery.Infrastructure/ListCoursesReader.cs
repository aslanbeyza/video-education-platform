using Microsoft.EntityFrameworkCore;
using Platform.Discovery.Application;
using Platform.Discovery.Contracts;
using Platform.Discovery.Domain;

namespace Platform.Discovery.Infrastructure;

public sealed class ListCoursesReader : ICourseListReader
{
    private readonly DiscoveryDbContext _db;

    public ListCoursesReader(DiscoveryDbContext db)
    {
        _db = db;
    }

    public async Task<CourseList> ReadAsync(PageWindow window, Guid? categoryId, CancellationToken cancellationToken)
    {
        var rows = _db.Entries.AsNoTracking().Where(entry => entry.IsListed);
        if (categoryId is Guid id)
        {
            rows = rows.Where(entry => entry.CategoryId == id);
        }

        var totalCount = await rows.CountAsync(cancellationToken);
        var items = await rows
            .OrderByDescending(entry => entry.PublishedAt)
            .ThenBy(entry => entry.CourseId)
            .Skip((window.Page - 1) * window.PageSize)
            .Take(window.PageSize)
            .Select(entry => new CourseListItem(entry.CourseId, entry.CourseName, entry.CategoryName))
            .ToListAsync(cancellationToken);

        return new CourseList(window.Page, window.PageSize, totalCount, items);
    }
}
