using Api.CronJobs;
using Hangfire;
using Hangfire.Storage;

namespace Api.Extensions;

public static class CronJobManager
{
    public static void AddCronJobs(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var jobStorage = scope.ServiceProvider.GetRequiredService<JobStorage>();
            var recurringJob = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
            var conn = jobStorage.GetConnection();

            foreach (var job in conn.GetRecurringJobs())
            {
                recurringJob.RemoveIfExists(job.Id);
            }

            var cronJobs = typeof(BaseCronJob).Assembly.GetTypes().Where(_ => _.BaseType == typeof(BaseCronJob)).ToList();

            foreach (var j in cronJobs)
            {
                var job = (BaseCronJob)ActivatorUtilities.CreateInstance(scope.ServiceProvider, j);
                Console.WriteLine($"Registering cron job: {j.Name}");

                recurringJob.AddOrUpdate(job.CronName, () => job.Execute(), job.CronExpression);
            }
        }
    }
}