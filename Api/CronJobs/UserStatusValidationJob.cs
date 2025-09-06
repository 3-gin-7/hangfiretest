using Api.Context;
using Hangfire;

namespace Api.CronJobs;

// example of cron job class with whatever logic
public class UserStatusValidationJob : BaseCronJob
{
    private readonly AppDbContext db;

    public override string CronName => "UserStatusValidationJob";
    public override string CronExpression => Cron.Minutely();
    // run con job at midnight everyday
    // public override string CronExpression => "0 0 * * *";

    public UserStatusValidationJob(AppDbContext db)
    {
        this.db = db;
    }

    public override async Task Execute()
    {
        Console.WriteLine("Executing UserStatusValidationJob...");
        var rand = new Random().Next(1, 11);

        Console.WriteLine($"Setting all users to active={rand%2==0} rand is: {rand}");

        var users = db.Users.ToList();

        foreach (var u in users)
        {
            u.IsActive = rand%2 == 0;
        }

        await db.SaveChangesAsync();
    }
}