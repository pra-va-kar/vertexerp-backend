using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VertexERP.API.Device.Helpers;
using VertexERP.Service.Device;

[Route("api/[controller]")]
[ApiController]
public class DeviceController : ControllerBase
{
    private readonly ILogger<DeviceController> _logger;
    private readonly IDeviceService _deviceService;
    private readonly ILogger<DeviceManager> _deviceManagerLogger;
    private readonly IConfiguration _configuration;

    // Inject ILogger, IConfiguration, and IDeviceService
    public DeviceController(
        ILogger<DeviceController> logger,
        ILogger<DeviceManager> deviceManagerLogger,
        IConfiguration configuration,
        IDeviceService deviceService)
    {
        _logger = logger;
        _deviceManagerLogger = deviceManagerLogger;
        _configuration = configuration;
        _deviceService = deviceService;
    }

    [HttpGet("FetchLogData")]
    public async Task<IActionResult> FetchLogData()
    {
        _logger.LogInformation("FetchLogData endpoint called.");

        var deviceManager = new DeviceManager(_deviceManagerLogger, _configuration);

        try
        {
            _logger.LogInformation("Attempting to connect to the device...");
            if (!deviceManager.ConnectToDevice())
            {
                return StatusCode(500, "Failed to connect to the device.");
            }

            int machineNumber = 1;
            var logs = deviceManager.FetchLogs(machineNumber);

            await _deviceService.StoreAttendance(logs);
            _logger.LogInformation("Logs stored successfully.");

            return Ok(logs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while fetching logs from the device.");
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
        finally
        {
            deviceManager.DisconnectFromDevice();
        }
    }
}
