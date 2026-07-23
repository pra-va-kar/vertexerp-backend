using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VertexERP.Common.Attributes;
using VertexERP.Service.Reviews;

namespace VertexERP.Service.BackgroundServices
{
    public class EmployeeReviewNotifier : IHostedService, IDisposable
    {
        private readonly ILogger<EmployeeReviewNotifier> _logger;
        private readonly IServiceProvider _serviceProvider;
        private Timer _reviewTimer;
        private readonly TimeSpan _reviewInterval;

        public EmployeeReviewNotifier(ILogger<EmployeeReviewNotifier> logger, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            var reviewIntervalInDays = configuration.GetValue<double>("EmployeeReviewNotificationInterval");
            _reviewInterval = TimeSpan.FromDays(reviewIntervalInDays);
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Employee Review Notifier is starting.");

            _reviewTimer = new Timer(ExecuteReviewTaskAsync, null, TimeSpan.Zero, _reviewInterval);

            return Task.CompletedTask;
        }

        private async void ExecuteReviewTaskAsync(object state)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var reviewsService = scope.ServiceProvider.GetRequiredService<IReviewsService>();

                try
                {
                    _logger.LogInformation("Starting employee review check...");
                    var employees = await reviewsService.GetEmployeesToBeReviewed();
                    foreach (var employee in employees)
                    {
                        await reviewsService.AddToPending(ReviewHelper.Review, employee.EmployeeId);    
                    }
                    var reviews = await reviewsService.GetEmployeesToBeNotified();
                    await reviewsService.NotifyEmployeeReviews(reviews);
                    _logger.LogInformation("Employee review check completed successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while checking employee reviews.");
                }
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Job Scheduler is stopping.");

            _reviewTimer?.Change(Timeout.Infinite, 0);
            _reviewTimer?.Dispose(); // Dispose here for immediate cleanup
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _reviewTimer?.Dispose();
        }
    }
}
