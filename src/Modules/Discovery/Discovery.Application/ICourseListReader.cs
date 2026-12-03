using Platform.Discovery.Contracts;
using Platform.Discovery.Domain;

namespace Platform.Discovery.Application;

public interface ICourseListReader
{
    Task<CourseList> ReadAsync(PageWindow window, Guid? categoryId, CancellationToken cancellationToken);
}
