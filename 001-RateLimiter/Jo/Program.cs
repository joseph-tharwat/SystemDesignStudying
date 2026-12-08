
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString()?? "unknoun", //limit each user/ip
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3, //no of requests
                QueueLimit = 1, // if the request will wait not automatic rejected
                Window = TimeSpan.FromSeconds(10) // time window
            }));

    options.OnRejected = async (context, _)=> await context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.");
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers();

app.Run();
