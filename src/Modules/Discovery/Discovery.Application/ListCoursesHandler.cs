using Platform.BuildingBlocks;
using Platform.Discovery.Contracts;
using Platform.Discovery.Domain;

namespace Platform.Discovery.Application;

public sealed class ListCoursesHandler : IListCourses
{
    private readonly ICourseListReader _reader;

    public ListCoursesHandler(ICourseListReader reader)
    {
        _reader = reader;
    }

    public async Task<Result<CourseList>> ListAsync(ListCoursesQuery query, CancellationToken cancellationToken)
    {
        if (!PageWindow.TryCreate(query.Page, query.PageSize, out var window)
            || !CategoryFilter.TryParse(query.CategoryId, out var categoryId))
        {
            return Result<CourseList>.Fail(DiscoveryErrors.InvalidPage);
        }

        var list = await _reader.ReadAsync(window, categoryId, cancellationToken);
        return Result<CourseList>.Ok(list);
    }
}
