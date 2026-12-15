using System.Security.Claims;
using ABEFWebApp.Data;
using ABEFWebApp.Models;

namespace ABEFWebApp.Middleware;

public class PageViewTrackingMiddleware
{
    private static readonly string[] SkipPrefixes =
    [
        "/css",
        "/js",
        "/images",
        "/lib",
        "/_framework",
        "/favicon.ico",
        "/Identity/Account/Logout"
    ];

    private readonly RequestDelegate _next;

    public PageViewTrackingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ApplicationDbContext db)
    {
        await _next(context);

        if (!HttpMethods.IsGet(context.Request.Method))
        {
            return;
        }

        var path = context.Request.Path.Value ?? "/";
        if (!ShouldTrack(path))
        {
            return;
        }

        // Avoid recording failed/auth-challenge responses as normal visits when redirected away.
        if (context.Response.StatusCode is < 200 or >= 400)
        {
            return;
        }

        var userId = context.User.Identity?.IsAuthenticated == true
            ? context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;

        db.PageViews.Add(new PageView
        {
            Path = TruncatePath(path),
            UserId = userId,
            VisitedAt = DateTime.UtcNow
        });

        try
        {
            await db.SaveChangesAsync();
        }
        catch
        {
            // Analytics must not break the site if logging fails.
        }
    }

    private static bool ShouldTrack(string path)
    {
        var lower = path.ToLowerInvariant();

        foreach (var prefix in SkipPrefixes)
        {
            if (lower.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        if (lower.Contains("/download", StringComparison.OrdinalIgnoreCase)
            || lower.Contains("/exportcsv", StringComparison.OrdinalIgnoreCase)
            || lower.Contains("/exportpdf", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (lower.EndsWith(".css", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".js", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".map", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".webp", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".gif", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".ico", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".woff", StringComparison.OrdinalIgnoreCase)
            || lower.EndsWith(".woff2", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }

    private static string TruncatePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return "/";
        }

        return path.Length <= 500 ? path : path[..500];
    }
}
