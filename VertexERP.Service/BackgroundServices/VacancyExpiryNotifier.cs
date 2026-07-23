using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VertexERP.Service.Vacancy;

namespace VertexERP.Service.BackgroundServices
{
    public class VacancyExpiryNotifier : IHostedService, IDisposable
    {
        private readonly ILogger<VacancyExpiryNotifier> _logger;
        private readonly IServiceProvider _serviceProvider;
        private Timer _vacancyTimer;
        private readonly TimeSpan _vacancyInterval;

        public VacancyExpiryNotifier(ILogger<VacancyExpiryNotifier> logger, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            var vacancyIntervalInDays = configuration.GetValue<double>("VacancyDeadlineNotificationInterval");
            _vacancyInterval = TimeSpan.FromDays(vacancyIntervalInDays);
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Vacancy Expiry Notifier is starting.");

            _vacancyTimer = new Timer(ExecuteVacancyTaskAsync, null, TimeSpan.Zero, _vacancyInterval);

            return Task.CompletedTask;
        }

        private async void ExecuteVacancyTaskAsync(object state)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var vacancyService = scope.ServiceProvider.GetRequiredService<IVacancyService>();

                try
                {         
                    _logger.LogInformation("Starting vacancy deadline check...");
                    var vacancies = await vacancyService.GetEndingVacancies();
                    await vacancyService.NotifyEndedVacancies(vacancies);
                    _logger.LogInformation("Vacancy deadline check completed successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while checking vacancy deadlines.");
                }
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Job Scheduler is stopping.");

            _vacancyTimer?.Change(Timeout.Infinite, 0);
            _vacancyTimer?.Dispose(); // Dispose here for immediate cleanup
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _vacancyTimer?.Dispose();
        }
    }
}
