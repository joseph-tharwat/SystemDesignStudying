using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Rate limiting configuration
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType =
            "application/json";

        await context.HttpContext.Response.WriteAsJsonAsync(
            new
            {
                StatusCode = 429,
                Message = "Too many requests. Try again later."
            },
            cancellationToken: token);
    };

    //options.AddFixedWindowLimiter("RateLimiting", opt =>
    //{
    //    opt.PermitLimit = 5;
    //    opt.Window = TimeSpan.FromMinutes(1);
    //    opt.QueueLimit = 0;


    //});

    //options.AddSlidingWindowLimiter("RateLimiting", opt =>
    //{
    //    opt.PermitLimit = 5;

    //    opt.Window = TimeSpan.FromMinutes(1);

    //    opt.SegmentsPerWindow = 10;

    //    opt.QueueLimit = 0;

    //    opt.AutoReplenishment = true;

    //    opt.QueueProcessingOrder = QueueProcessingOrder.NewestFirst;
    //});



    //options.AddTokenBucketLimiter("RateLimiting", opt =>
    //{
    //    opt.TokenLimit = 5;

    //    opt.ReplenishmentPeriod = TimeSpan.FromSeconds(10);

    //    opt.TokensPerPeriod = 2;

    //    opt.QueueLimit = 3;

    //    opt.AutoReplenishment = true;

    //    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    //});



    options.AddConcurrencyLimiter("RateLimiting", opt =>
    {
        opt.PermitLimit = 3;

        opt.QueueLimit = 2;

        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });


});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
