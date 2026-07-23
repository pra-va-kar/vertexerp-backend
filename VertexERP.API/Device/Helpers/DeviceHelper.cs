using VertexERP.Service.Device;
using zkemkeeper;
using Microsoft.Extensions.Configuration;

namespace VertexERP.API.Device.Helpers
{
    public class DeviceManager
    {
        private readonly ILogger<DeviceManager> _logger;
        private readonly IConfiguration _configuration;
        private CZKEM _objCZKEM;

        private readonly string _deviceIpAddress;
        private readonly int _devicePort;

        public DeviceManager(ILogger<DeviceManager> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            _objCZKEM = new CZKEM();

            _deviceIpAddress = _configuration.GetValue<string>("DeviceSettings:IpAddress");
            _devicePort = _configuration.GetValue<int>("DeviceSettings:NetPort");
        }

        // Connect method (uses values from configuration)
        public bool ConnectToDevice()
        {
            _logger.LogInformation($"Attempting to connect to the device at {_deviceIpAddress}:{_devicePort}...");
            if (!_objCZKEM.Connect_Net(_deviceIpAddress, _devicePort))
            {
                _logger.LogError("Connection to the device failed.");
                return false;
            }
            _logger.LogInformation("Connection successful.");
            return true;
        }

        // Disconnect method
        public void DisconnectFromDevice()
        {
            _logger.LogInformation("Disconnecting from the device...");
            _objCZKEM.Disconnect();
            _logger.LogInformation("Disconnected successfully.");
        }

        // Fetch logs method (updated based on your function)
        public List<LogEntryDto> FetchLogs(int machineNumber)
        {
            var logs = new List<LogEntryDto>();

            if (!_objCZKEM.ReadAllGLogData(machineNumber))
            {
                _logger.LogError("Failed to read logs from the device.");
                throw new Exception("Failed to read logs from the device.");
            }

            string enrollNumber;
            int verifyMode, inOutMode, year, month, day, hour, minute, second;
            int workCode = 0;

            while (_objCZKEM.SSR_GetGeneralLogData(
                machineNumber,
                out enrollNumber,
                out verifyMode,
                out inOutMode,
                out year,
                out month,
                out day,
                out hour,
                out minute,
                out second,
                ref workCode))
            {
                if (!uint.TryParse(enrollNumber, out uint enrollNumberUInt))
                {
                    continue;  // Skip invalid enroll number
                }

                logs.Add(new LogEntryDto
                {
                    EnrollNumber = enrollNumberUInt,
                    VerifyMode = verifyMode,
                    InOutMode = inOutMode,
                    LogTime = new DateTime(year, month, day, hour, minute, second),
                });
            }

            _logger.LogInformation($"Fetched {logs.Count} log entries from the device.");
            return logs;
        }
    }
}
