using System.Net.Http.Json;

namespace TsebeCareerPrep.Mvc.Middleware;

public sealed class WebsiteActivityMiddleware(RequestDelegate next, ILogger<WebsiteActivityMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context, IHttpClientFactory clients)
    {
        var path = context.Request.Path.Value ?? "/";
        if (path.StartsWith("/lib/", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/css/", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/js/", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/images/", StringComparison.OrdinalIgnoreCase) || Path.HasExtension(path)) { await next(context); return; }

        var visitorId = context.Request.Cookies["TsebeCareerPrep.Visitor"];
        if (string.IsNullOrWhiteSpace(visitorId))
        {
            visitorId = Guid.NewGuid().ToString("N");
            context.Response.Cookies.Append("TsebeCareerPrep.Visitor", visitorId, new CookieOptions
            {
                HttpOnly = true, Secure = context.Request.IsHttps, SameSite = SameSiteMode.Lax,
                IsEssential = true, MaxAge = TimeSpan.FromDays(365), Path = "/"
            });
        }

        await next(context);
        if (context.Response.StatusCode >= 500) return;

        try
        {
            using var response = await clients.CreateClient("WebsiteAnalytics").PostAsJsonAsync("api/WebsiteAnalytics/visit", new
            {
                visitorId,
                pagePath = path,
                activityType = HttpMethods.IsGet(context.Request.Method) ? "PageView" : "Action"
            }, context.RequestAborted);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogWarning(ex, "Website activity could not be recorded for {PagePath}.", path);
        }
    }
}
