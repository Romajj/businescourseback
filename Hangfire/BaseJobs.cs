using Hangfire;

namespace businessKyrsBack.Hangfire
{
    public abstract class BaseJobs
    {
        public abstract Task Execute();
        public virtual Func<string> CronTime => Cron.Daily;
        public virtual TimeZoneInfo TimeZoneInfo => TimeZoneInfo.Local;
    }
}