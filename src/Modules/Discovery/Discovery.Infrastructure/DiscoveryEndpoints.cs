using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Platform.Discovery.Contracts;

namespace Platform.Discovery.Infrastructure;

public static class DiscoveryEndpoints
{
    public static IEndpointRouteBuilder MapDiscoveryEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/discovery/courses", List);
        return app;
    }

    private static async Task<IResult> List(
        string? page,
        string? pageSize,
        string? categoryId,
        IListCourses courses,
        CancellationToken cancellationToken)
    {
        var result = await courses.ListAsync(new ListCoursesQuery(page, pageSize, categoryId), cancellationToken);
        if (!result.IsSuccess)
        {
            return Results.Json(new ErrorBody(result.Error!), statusCode: StatusCodes.Status400BadRequest);
        }

        return Results.Ok(result.Value);
    }

    private sealed record ErrorBody(string Code);
}
