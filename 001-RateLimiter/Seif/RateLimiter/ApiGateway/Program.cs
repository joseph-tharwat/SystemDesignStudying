using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddRateLimiter(
    options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        options.OnRejected = async (context, _) =>
        {
            await context.HttpContext.Response.WriteAsJsonAsync("Too many requests. Please try again later.");
        };

        // Fixed window per IP
        options.AddPolicy("IPBased", HttpContext =>
        {
            var userIPAdress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: userIPAdress,
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 3,
                    Window = TimeSpan.FromSeconds(30),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }
               );
        });

        options.AddPolicy("TokenBucket", HttpContext =>
        {
        var userIPAdress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetTokenBucketLimiter(
            partitionKey: userIPAdress,
            factory: _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit = 5,
                TokensPerPeriod = 2,
                ReplenishmentPeriod = TimeSpan.FromSeconds(10),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });
    });
var app = builder.Build();
app.UseRateLimiter();
app.MapReverseProxy();

//app.MapGet("/", () => "Hello World!");

app.Run();
