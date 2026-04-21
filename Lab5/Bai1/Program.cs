using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("public", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromHours(1);
    });

    options.AddFixedWindowLimiter("premium", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromHours(1);
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

var app = builder.Build();

app.Use(async (context, next) =>
{
    await next();

    if (context.Response.StatusCode == 429)
    {
        var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("RateLimitLog");
        logger.LogWarning("Request rate limit - IP: {IP}, Path: {Path}, Time: {Time}",
            context.Connection.RemoteIpAddress,
            context.Request.Path,
            DateTime.Now);
    }
});

app.UseRateLimiter();

app.MapGet("/public", () => Results.Ok(new
{
    message = "Public endpoint",
    limit = "200 requests/hour"
})).RequireRateLimiting("public");

app.MapGet("/premium", (HttpRequest request) =>
{
    var role = request.Headers["X-Role"].FirstOrDefault();
    if (role != "Premium")
        return Results.Json(new { error = "Bạn cần role Premium để truy cập endpoint này." }, statusCode: 403);

    return Results.Ok(new
    {
        message = "Premium endpoint",
        limit = "1000 requests/hour"
    });
}).RequireRateLimiting("premium");

app.Run();
