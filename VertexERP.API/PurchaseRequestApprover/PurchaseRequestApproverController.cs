using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.EmailService;
using VertexERP.Service.PurchaseRequestApproval;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace VertexERP.API.PurchaseRequestApprover
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PurchaseRequestApproverController : ControllerBase
    {
        private readonly IPurchaseRequestApproverService _purchaseRequestApprovalService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly Serilog.ILogger _logger;
        private readonly IEmailSender _emailSender;
        private readonly IPurchaseRequestApprovalRepository _purchaseRequestApprovalRepository;
        private readonly IPurchaseRequestRepository _purchaseRequestRepository;
        private readonly IConfiguration _configuration;

        public PurchaseRequestApproverController(IPurchaseRequestApproverService purchaseRequestApprovalService, UserManager<ApplicationUser> userManager, Serilog.ILogger logger, IEmailSender emailSender, IPurchaseRequestApprovalRepository purchaseRequestApprovalRepository, IPurchaseRequestRepository purchaseRequestRepository, IConfiguration configuration)
        {
            _purchaseRequestApprovalService = purchaseRequestApprovalService;
            _userManager = userManager;
            _logger = logger;
            _emailSender = emailSender;
            _purchaseRequestApprovalRepository = purchaseRequestApprovalRepository;
            _purchaseRequestRepository = purchaseRequestRepository;
            _configuration = configuration;
        }
        [HttpGet("my-approvals-needed")]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var pagedRequests = await _purchaseRequestApprovalService.FilterMyRequest(filter);
            return Ok(new ApiResponse() { Data = pagedRequests });
        }
        [HttpPut("Forward")]
        public async Task<IActionResult> Forward(ForwardPurchaseRequestApprovalDto forwardRequestDto)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(forwardRequestDto.NewApprover);
                if (user == null || user?.IsActive == false) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "New Approver can't be found." } });

                var role = await _userManager.GetRolesAsync(user);
                if (role.Contains("User")) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "User can't be assigned as new approver." } });
                await _purchaseRequestApprovalService.ForwardPurchaseRequest(forwardRequestDto.PurchaseRequestApprovalId, forwardRequestDto.Remarks, forwardRequestDto.NewApprover);
                var newApprover = await _userManager.FindByIdAsync(forwardRequestDto.NewApprover);
                var purchaserequestApproval = await _purchaseRequestApprovalRepository.GetById(forwardRequestDto.PurchaseRequestApprovalId);
                var purchaseRequestName = await _purchaseRequestRepository.GetById(purchaserequestApproval.PurchaseRequestId);
                _ = Task.Run(() => SendPurchaseRequestForwarderEmail(newApprover.FullName ?? "User", newApprover.Email, purchaseRequestName.Name));
                return Ok(new ApiResponse() { Data = "Forwarded successfully." });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while forwarding request." } });

            }
        }
        
        [HttpPut("Reject")]
        public async Task<IActionResult> Reject(PurchaseRequestApproverStatusDto rejectRequest)
        {
            try
            {
                await _purchaseRequestApprovalService.RejectPurchaseRequest(rejectRequest.PurchaseRequestApprovalId, rejectRequest.Remarks);
                return Ok(new ApiResponse() { Data = "Rejected successfully." });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while rejecting request." } });

            }
        }
        [HttpPut("Approve")]
        public async Task<IActionResult> Approve(PurchaseRequestApproverStatusDto request)
        {
            try
            {
                await _purchaseRequestApprovalService.ApprovePurchaseRequest(request.PurchaseRequestApprovalId, request.Remarks);
                return Ok(new ApiResponse() { Data = "Approved successfully." });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while approving request." } });

            }
        }
        private async Task SendPurchaseRequestForwarderEmail(string user, string email, string purchaseRequestName)
        {
            var subject = "RFQ Forwarded Notification";
            var body = $@"
            <html>
            <body>
                <p>Dear {user},</p>
                <p>This is to inform you that Request for Quotation (RFQ), {purchaseRequestName}, has been forwarded to you.</p>
                <p><a href='{_configuration["EmailSettings:FrontEndApplicationUrl"]}'>Click here to login</a></p>
                <p>Thank you</p>
                <p></p>
            </body>
            </html>";
            var message = new Message(new List<string> { email }, subject, body, null);

            await _emailSender.SendEmailAsync(message);
        }
    }
}
