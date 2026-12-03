using Platform.BuildingBlocks;

namespace Platform.Discovery.Contracts;

public interface IListCourses
{
    Task<Result<CourseList>> ListAsync(ListCoursesQuery query, CancellationToken cancellationToken);
}
