using Api.Context;
using Api.Endpoints;
using Api.Extensions;
using Api.Interfaces;
using Api.Services;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection"));
});

builder.Services.AddDbContext<HangfireDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("HangfireDb"));
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHangfire(_ =>
{
    _.UseSimpleAssemblyNameTypeSerializer().UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("HangfireDb"), new SqlServerStorageOptions()
    {
        QueuePollInterval = TimeSpan.FromSeconds(15)
    });
});

builder.Services.AddHangfireServer();
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddTransient<ISchedulerService, SchedulerService>();

var app = builder.Build();

// add hangfire dashboard

app.UseHangfireDashboard();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapUserEndpoints();

app.ApplyMigrations();
app.AddCronJobs();


app.UseHttpsRedirection();

app.MapGet("/ping", () => Results.Ok("Pong"));

// app.MapGet("/job-enqueue", (IBackgroundJobClient bgClient, ITestService testService) =>
// {
//     Console.WriteLine($"{DateTime.UtcNow} - Scheduling job from request");

//     bgClient.Enqueue<ITestService>(_ => _.DoSimpleWork());

//     return Results.Ok("ok");
// });


// app.MapGet("/job-schedule", (IBackgroundJobClient bgClient) =>
// {
//     Console.WriteLine($"{DateTime.UtcNow} - Scheduling job from request");

//     bgClient.Schedule(() => Console.WriteLine("schedule job"), TimeSpan.FromSeconds(10));

//     return Results.Ok("ok");
// });

// app.MapGet("/job-cron", (IRecurringJobManager recjob) =>
// {
//     Console.WriteLine($"{DateTime.UtcNow} - adding cron job");

//     recjob.AddOrUpdate("myjob", () => Console.WriteLine($"{DateTime.UtcNow} - cron job"), Cron.Minutely);


//     return Results.Ok("ok");
// });


app.Run();
