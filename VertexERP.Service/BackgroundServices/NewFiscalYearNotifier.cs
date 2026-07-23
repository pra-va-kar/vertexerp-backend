using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VertexERP.Service.FiscalYear;

namespace VertexERP.Service.BackgroundServices
{
    public class NewFiscalYearNotifier : IHostedService, IDisposable
    {
        private readonly ILogger<NewFiscalYearNotifier> _logger;
        private readonly IServiceProvider _serviceProvider;
        private Timer _fiscalYearTimer;
        private readonly TimeSpan _fiscalYearInterval;

        public NewFiscalYearNotifier(ILogger<NewFiscalYearNotifier> logger, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            var fiscalYearIntervalInDays = configuration.GetValue<double>("FiscalYearEndNotificationInterval");
            _fiscalYearInterval = TimeSpan.FromDays(fiscalYearIntervalInDays);
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("New fiscal year notifier is starting.");
            _fiscalYearTimer = new Timer(ExecuteFiscalYearTaskAsync, null, TimeSpan.Zero, _fiscalYearInterval);

            return Task.CompletedTask;
        }

        private async void ExecuteFiscalYearTaskAsync(object state)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var fiscalYearService = scope.ServiceProvider.GetRequiredService<IFiscalYearService>();

                try
                {
                    _logger.LogInformation("Starting fiscal year change check...");
                    await fiscalYearService.SetFiscalYear();
                    _logger.LogInformation("Fiscal year change check completed successfully.");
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
