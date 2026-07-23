using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VertexERP.Service.Device;
using VertexERP.API.Device.Helpers;

namespace VertexERP.Service.BackgroundServices
{
    public class DeviceLogFetcher : IHostedService, IDisposable
    {
        private readonly ILogger<DeviceLogFetcher> _logger;
        private readonly IServiceProvider _serviceProvider;
        private Timer _deviceTimer;
        private readonly TimeSpan _fetchInterval;
        private readonly ILogger<DeviceManager> _deviceManagerLogger;

        public DeviceLogFetcher(IServiceProvider serviceProvider, IConfiguration configuration, ILogger<DeviceLogFetcher> logger,   ILogger<DeviceManager> deviceManagerLogger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _deviceManagerLogger = deviceManagerLogger;
            var fetchIntervalInMinutes = configuration.GetValue<int>("DeviceLogFetchInterval");
            _fetchInterval = TimeSpan.FromMinutes(fetchIntervalInMinutes);

        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Device Log Fetcher is starting.");
            _deviceTimer = new Timer(ExecuteFetchTaskAsync, null, TimeSpan.Zero, _fetchInterval);
            return Task.CompletedTask;
        }

        private async void ExecuteFetchTaskAsync(object state)
        {
            _logger.LogInformation("Starting device log fetch task.");

            using (var scope = _serviceProvider.CreateScope())
            {
                var deviceService = scope.ServiceProvider.GetRequiredService<IDeviceService>();
                var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>(); 
                var deviceManager = new DeviceManager(_deviceManagerLogger, configuration);

                try
                {
                    if (!deviceManager.ConnectToDevice())
                    {
                        _logger.LogError("Failed to connect to the device.");
                    }
                    int machineNumber = 1; // Replace with actual machine number if required.
                    var logs = deviceManager.FetchLogs(machineNumber);

                    // Optional: Save logs to the database.
                    await deviceService.StoreAttendance(logs);
                    deviceManager.DisconnectFromDevice();
                    _logger.LogInformation("Device logs fetched and stored successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while fetching device logs.");
                }
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Device Log Fetcher is stopping.");
            _deviceTimer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _deviceTimer?.Dispose();
        }
    }
}
