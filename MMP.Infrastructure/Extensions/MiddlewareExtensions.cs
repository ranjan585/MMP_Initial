// MMP.Infrastructure/Middleware/MiddlewareExtensions.cs
using Microsoft.AspNetCore.Builder;

namespace MMP.Infrastructure.Middleware;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseMmpExceptionHandling(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionHandlingMiddleware>();
}