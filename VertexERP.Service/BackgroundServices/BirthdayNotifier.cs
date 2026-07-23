using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VertexERP.Service.BirthdayNotification;

namespace VertexERP.Service.BackgroundServices
{
    public class BirthdayNotifier : IHostedService, IDisposable
    {
        private readonly ILogger<BirthdayNotifier> _logger;
        private readonly IServiceProvider _serviceProvider;
        private Timer _fiscalYearTimer;
        private readonly TimeSpan _birthdayInterval;

        public BirthdayNotifier(ILogger<BirthdayNotifier> logger, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            var birthdayNotificationInterval = configuration.GetValue<double>("BirthdayNotificationInterval");
            _birthdayInterval = TimeSpan.FromHours(birthdayNotificationInterval);
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Birthday Notification starting.");
            _fiscalYearTimer = new Timer(BirthdayNotificationTaskAsync, null, TimeSpan.Zero, _birthdayInterval);

            return Task.CompletedTask;
        }

        private async void BirthdayNotificationTaskAsync(object state)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var birthdayNotificationService = scope.ServiceProvider.GetRequiredService<IBirthdayNotificationService>();

                try
                {
                    _logger.LogInformation("Start birtday notification");
                    await birthdayNotificationService.CheckBirthDay();
                    _logger.LogInformation("Birthday notification completed successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while checking vacancy deadlines.");
                }
            }
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Birthday notification Job Scheduler is stopping.");

            _fiscalYearTimer?.Change(Timeout.Infinite, 0);
            _fiscalYearTimer?.Dispose(); // Dispose here for immediate cleanup

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _fiscalYearTimer?.Dispose();
        }
    }
}

