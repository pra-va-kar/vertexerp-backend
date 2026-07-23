using VertexERP.Common.Response;
using VertexERP.Service.EmailService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Net.NetworkInformation;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Net;

namespace VertexERP.API.Health
{
    [Route("health")]
    [ApiController]
    public class HealthCheckController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly Serilog.ILogger _logger;
        private readonly IEmailSender _emailSender;

        public HealthCheckController(IConfiguration configuration, Serilog.ILogger logger, IEmailSender emailSender)
        {
            _configuration = configuration;
            _logger = logger;
            _emailSender = emailSender;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            try
            {
                string machineId = string.Empty;
                DateTime commitDate = DateTime.Parse(ThisAssembly.Git.CommitDate);

                foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (networkInterface.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                        networkInterface.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                        networkInterface.OperationalStatus == OperationalStatus.Up)
                    {
                        machineId = networkInterface.GetPhysicalAddress().ToString();
                    }
                }
                var serverStatus = new
                {
                    machineId = machineId,
                    commit = ThisAssembly.Git.Commit,
                    branch = ThisAssembly.Git.Branch,
                    commitDate = commitDate.ToLongDateString(),
                    commitTime = commitDate.TimeOfDay,
                    upTime = Program.GetUpTime(),
                    restartTime = Program.GetRestartTime(),
                    isDatabaseConnected = CheckDatabaseConnectivity(),
                    isPdfExportHealthy = await CheckPDFExportStatus()
                };
                return Ok(serverStatus);
            }
            catch (Exception ex)
            {
                _logger.Error("Exception while fetching health:", ex);
                throw new Exception(ex.Message);
            }
        }

        [AllowAnonymous]
        [HttpGet("email-status")]
        public async Task<IActionResult> CheckEmail(string targetEmail)
        {
            try
            {
                var subject = "Email Check !!";
                var body = $@"
                            <html>
                            <body>
                                <p>If you are seeing this email, Email server is working fine.</p>
                            </body>
                            </html>";
                var message = new Message(new List<string> { targetEmail }, subject, body, null);
                await _emailSender.SendEmailAsync(message);
                return Ok("Email sent successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error("Exception while sending email:", ex);
                throw new Exception(ex.Message);
            }
        }

        private bool CheckDatabaseConnectivity()
        {
            try
            {
                string connectionString = _configuration.GetConnectionString(ApplicationConstants.DefaultConnection);
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Exception while Connection to database:", ex);
                return false;
            }
        }

        private async Task<bool> CheckPDFExportStatus()
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var url = _configuration["PDFExportUrl"] + "health";
                    HttpResponseMessage response = await httpClient.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Exception while fetching health.", ex);
                throw;
            }
        }
    }
}
