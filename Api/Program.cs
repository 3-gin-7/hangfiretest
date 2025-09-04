using Hangfire;
using Hangfire.InMemory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHangfire(_ =>
{
    _.UseSimpleAssemblyNameTypeSerializer().UseRecommendedSerializerSettings()
    .UseInMemoryStorage();
});

builder.Services.AddHangfireServer();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/ping", () => Results.Ok("Pong"));
app.MapGet("/job", (IBackgroundJobClient bgClient) =>
{
    Console.WriteLine($"{DateTime.UtcNow} - Scheduling job from request");
    bgClient.Schedule(() => Console.WriteLine($"{DateTime.UtcNow} - Hello from bg client"), TimeSpan.FromSeconds(1));

    return Results.Ok("ok");
});

app.Run();
