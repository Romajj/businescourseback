using businessKyrsBack.EmailSender;
using businessKyrsBack.EmailSender.Models;
using businessKyrsBack.Razor;

namespace businessKyrsBack.Configurations
{
    public static class EmailSenderConfig
    {
        public static IServiceCollection AddEmailSenderConfig(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            services.Configure<EmailSenderSettings>(
                configuration.GetSection(EmailSenderSettings.Key)
            );
            services.AddTransient<EmailSender.EmailSender>();
            services.AddTransient<RazorRenderer>();
            services.AddTransient<EmailVerificationService>();
            return services;
        }
    }
}
