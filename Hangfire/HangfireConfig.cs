using crmGirlBack.Configurations;
using Hangfire;
using Hangfire.PostgreSql;

namespace businessKyrsBack.Hangfire
{
    public static class HangfireConfig
    {
        public static IServiceCollection AddHangfireConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHangfire(
                    opt => opt
                            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                            .UseFilter(
                                    new AutomaticRetryAttribute
                                    {
                                        Attempts = 0
                                    }
                                    )
                            .UseSimpleAssemblyNameTypeSerializer()
                            .UseRecommendedSerializerSettings()
                            .UsePostgreSqlStorage(configuration.GetConnectionString("DefaultConnection"))
                    );

            services.AddHangfireServer();
            services.AddHangfireJobs();
            return services;
        }

        public static IServiceCollection AddHangfireJobs(this IServiceCollection services)
        {
            services.AutoAddScopeByBaseType<BaseJobs>(services.AddScopeWithTwoParams);
            return services;
        }

        public static void AddHangfireJobs(this IApplicationBuilder app)
        {
            app.UseHangfireDashboard();

            using (var scope = app.ApplicationServices.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;
            
                var jobs = serviceProvider.GetServices<BaseJobs>();
                foreach (var job in jobs)
                {
                    RecurringJob.AddOrUpdate(
                        job.GetType().Name, () =>  job.Execute(), job.CronTime, job.TimeZoneInfo);
                }
            }
        }
    }
}