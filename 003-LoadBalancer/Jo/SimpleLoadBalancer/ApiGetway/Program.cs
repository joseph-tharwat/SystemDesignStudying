

using System.Net.Sockets;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddDnsDestinationResolver(options =>{
        options.RefreshPeriod = TimeSpan.FromSeconds(10); //refresh the ip lists every 10 sec
        options.AddressFamily = AddressFamily.InterNetwork; //IPv4 (used in docker)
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

app.UseAuthorization();

app.MapReverseProxy();

app.Run();
