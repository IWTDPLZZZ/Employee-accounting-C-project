using System.Security.Cryptography;
using System.Text;

namespace EmployeeAccounting.Api.Middleware;

public class ApiTokenMiddleware
{
    private const string BearerPrefix = "Bearer ";
    private readonly RequestDelegate _next;
    private readonly string _expectedToken;

    public ApiTokenMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _expectedToken = configuration["Auth:ApiToken"] ?? string.Empty;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/health", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        var providedToken = ExtractToken(context.Request);
        if (string.IsNullOrEmpty(_expectedToken) ||
            string.IsNullOrEmpty(providedToken) ||
            !FixedTimeEquals(providedToken, _expectedToken))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized" });
            return;
        }

        await _next(context);
    }

    private static string? ExtractToken(HttpRequest request)
    {
        if (request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            var value = authHeader.ToString().Trim();
            if (value.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return value[BearerPrefix.Length..].Trim();
            }
        }

        if (request.Headers.TryGetValue("X-Api-Key", out var apiKeyHeader))
        {
            return apiKeyHeader.ToString().Trim();
        }

        return null;
    }

    private static bool FixedTimeEquals(string left, string right)
    {
        var leftBytes = Encoding.UTF8.GetBytes(left);
        var rightBytes = Encoding.UTF8.GetBytes(right);
        return leftBytes.Length == rightBytes.Length &&
               CryptographicOperations.FixedTimeEquals(leftBytes, rightBytes);
    }
}
