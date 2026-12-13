using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<RateLimiter.Services.ProductService>();
builder.Services.AddControllers();
//builder.Services.AddRateLimiter(options =>
//{
//    options.AddFixedWindowLimiter("fixed", opt =>
//    {
//        opt.PermitLimit = 5;
//        opt.Window = TimeSpan.FromSeconds(10);
//        opt.QueueLimit = 0;
//    });
//    options.AddTokenBucketLimiter("TokenBucket", opt =>
//    {
//        opt.TokenLimit = 5;
//        opt.ReplenishmentPeriod = TimeSpan.FromSeconds(10);
//        opt.TokensPerPeriod = 2;
//        opt.QueueLimit = 0;
//    });

//    // Status code 429 for too many requests
//    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

//    // Customize the response 
//    options.OnRejected = async (context, _) =>
//    {
//        await context.HttpContext.Response.WriteAsJsonAsync("Too many requests. Please try again later.");
//    };

//    // adding FixedWindow with policy - per IP address
//    options.AddPolicy("IPBased", HttpContext =>
//    {
//        var userIPAdress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
//        return RateLimitPartition.GetFixedWindowLimiter(
//            partitionKey: userIPAdress,
//            factory: _ => new FixedWindowRateLimiterOptions
//            {
//                PermitLimit = 3,
//                Window = TimeSpan.FromSeconds(30),
//                QueueLimit = 0,
//                AutoReplenishment = true
//            }
//           );
//    }
//        );
//});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

//app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

app.Run();
