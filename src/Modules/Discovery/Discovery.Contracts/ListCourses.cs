namespace Platform.Discovery.Contracts;

public sealed record ListCoursesQuery(string? Page, string? PageSize, string? CategoryId);

public sealed record CourseListItem(Guid CourseId, string CourseName, string CategoryName);

public sealed record CourseList(
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyList<CourseListItem> Items);
