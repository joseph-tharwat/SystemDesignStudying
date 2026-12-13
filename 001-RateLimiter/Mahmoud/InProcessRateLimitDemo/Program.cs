using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddRateLimiter(options =>
{
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";

        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

            await context.HttpContext.Response.WriteAsJsonAsync(new
            {
                error = "Toooooooooo Many Requests",
                retryAfterSeconds = retryAfter.TotalSeconds
            }, token);
        }
        else
        {
            await context.HttpContext.Response.WriteAsJsonAsync(new
            {
                error = "Rate limit exceeded, Please try again later"
            }, token);
        }
    };

    options.AddFixedWindowLimiter("fixed", policy =>
    {
        policy.PermitLimit = 4;
        policy.Window = TimeSpan.FromSeconds(10);
        policy.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        policy.QueueLimit = 0;
    });

    options.AddTokenBucketLimiter("token-bucket", policy =>
    {
        policy.TokenLimit = 10;
        policy.ReplenishmentPeriod = TimeSpan.FromSeconds(5);
        policy.TokensPerPeriod = 2;
        policy.QueueLimit = 0;
    });

    options.AddPolicy("per-ip", httpContext =>
    {
        var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: clientIp,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromSeconds(15),
                QueueLimit = 0
            });
    });
});


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseRateLimiter();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

//var summaries = new[]
//{
//    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
//};

//app.MapGet("/weatherforecast", () =>
//{
//    var forecast =  Enumerable.Range(1, 5).Select(index =>
//        new WeatherForecast
//        (
//            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//            Random.Shared.Next(-20, 55),
//            summaries[Random.Shared.Next(summaries.Length)]
//        ))
//        .ToArray();
//    return forecast;
//})
//.WithName("GetWeatherForecast");



app.MapGet("/api/public", () => Results.Ok(new { message = "Public without limits" }));

app.MapGet("/api/fixed", () => Results.Ok(new { message = "Fixed window endpoint" }))
   .RequireRateLimiting("fixed");

app.MapGet("/api/token", () => Results.Ok(new { message = "Token bucket endpoint" }))
   .RequireRateLimiting("token-bucket");

app.MapGet("/api/secure", () => Results.Ok(new { message = "Rate-limited per IP" }))
   .RequireRateLimiting("per-ip");


app.Run();