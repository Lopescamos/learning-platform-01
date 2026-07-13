using eb12258u20241d958.API.Shared.Infrastructure.Pipeline.Middleware.Components;

namespace eb12258u20241d958.API.Shared.Infrastructure.Pipeline.Middleware.Extensions;

/// <summary>Middleware registration extensions.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalExceptionHandlerMiddleware>();
    }
}
