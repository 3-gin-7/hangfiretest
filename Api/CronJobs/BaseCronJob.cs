using Hangfire;

namespace Api.CronJobs;

public class BaseCronJob
{
    public virtual string CronName => "BaseCronJob";
    public virtual string CronExpression => Cron.Daily();
    public virtual Task Execute() => Task.CompletedTask;
}