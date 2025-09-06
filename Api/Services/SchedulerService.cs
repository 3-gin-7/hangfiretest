using Api.Context;
using Api.Interfaces;
using Hangfire;

namespace Api.Services;

public class SchedulerService : ISchedulerService
{
    private readonly AppDbContext db;
    private readonly IBackgroundJobClient backgroundJobClient;

    public SchedulerService(AppDbContext db, IBackgroundJobClient backgroundJobClient)
    {
        this.db = db;
        this.backgroundJobClient = backgroundJobClient;
    }

    public void SendGreetingEmail(int userId)
    {
        var user = db.Users.First(_ => _.Id == userId);

        var message = $"Hello, {user.Username}! Welcome to our service.";

        backgroundJobClient.Schedule<IEmailService>(_ => _.SendEmail(user.Email, message), TimeSpan.FromSeconds(30));
    }

}