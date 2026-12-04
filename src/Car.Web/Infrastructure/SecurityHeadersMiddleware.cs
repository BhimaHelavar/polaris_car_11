namespace Car.Web.Infrastructure;

/// <summary>Adds the basic response headers every page and API call should carry.</summary>
public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;
        headers["X-Content-Type-Options"] = "nosniff";
        headers["Referrer-Policy"] = "no-referrer";
        headers["Content-Security-Policy"] = "frame-ancestors 'none'";
        return next(context);
    }
}
