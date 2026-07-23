using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.EmailService;
using VertexERP.Service.PurchaseRequestApproval;
using VertexERP.Service.VendorProposalApprover;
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
    public class VendorProposalApproverController : ControllerBase
    {
        private readonly IVendorProposalApproverService _vendorProposalApprovalService;
        private readonly IVendorProposalApproverRepository _vendorProposalApprovalRepository;
        private readonly IVendorProposalRepository _vendorProposalRepository;
        private readonly IPurchaseRequestItemRepository _purchaseRequestItemRepository;
        private readonly IVenderRepository _vendorRepository;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly Serilog.ILogger _logger;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        public VendorProposalApproverController(IVendorProposalApproverService vendorProposalApprovalService, IVendorProposalApproverRepository vendorProposalApprovalRepository, IVenderRepository vendorRepository,
        IHttpContextProvider httpContextProvider, UserManager<ApplicationUser> userManager, Serilog.ILogger logger, IEmailSender emailSender, IVendorProposalRepository vendorProposalRepository, IPurchaseRequestItemRepository purchaseRequestItemRepository, IConfiguration configuration)
        {
            _vendorProposalApprovalService = vendorProposalApprovalService;
            _vendorProposalApprovalRepository = vendorProposalApprovalRepository;
            _httpContextProvider = httpContextProvider;
            _vendorRepository = vendorRepository;
            _userManager = userManager;
            _logger = logger;
            _emailSender = emailSender;
            _vendorProposalRepository = vendorProposalRepository;
            _purchaseRequestItemRepository = purchaseRequestItemRepository;
            _configuration = configuration;
        }
        [HttpGet("my-approvals-needed")]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var pagedRequests = await _vendorProposalApprovalService.FilterMyRequest(filter);
            return Ok(new ApiResponse() { Data = pagedRequests });
        }
        
        [HttpPut("Reject")]
        public async Task<IActionResult> Reject(VendorProposalStatusDto rejectRequest)
        {
            try
            {
                await _vendorProposalApprovalService.RejectVendorRequest(rejectRequest.VendorRequestApprovalId, rejectRequest.Remarks);
                var vendorProposalApproval = await _vendorProposalApprovalRepository.GetById(rejectRequest.VendorRequestApprovalId);
                var purchaseRequestItems = await _purchaseRequestItemRepository.FindByCondition(x => x.PurchaseRequestId == vendorProposalApproval.PurchaseRequestId);
                var purchasereqitemId = purchaseRequestItems.FirstOrDefault();
                var requester = await _vendorProposalRepository.FindByCondition(x => x.PurchaseRequestItemId == purchasereqitemId.Id);
                var bidCreator = requester.FirstOrDefault();
                var user = await _userManager.FindByIdAsync(bidCreator.CreatedBy);
                _ = Task.Run(() => SendBIDRejectEmail(user.FullName ?? "User", user.Email));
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
        public async Task<IActionResult> Approve(VendorProposalStatusDto request)
        {
            try
            {
                await _vendorProposalApprovalService.ApproveVendorRequest(request.VendorRequestApprovalId, request.Remarks);
                var vendorProposalApproval = await _vendorProposalApprovalRepository.GetById(request.VendorRequestApprovalId);
                var purchaseRequestItems = await _purchaseRequestItemRepository.FindByCondition(x=> x.PurchaseRequestId == vendorProposalApproval.PurchaseRequestId);
                var purchasereqitemId = purchaseRequestItems.FirstOrDefault();
                var requester = await _vendorProposalRepository.FindByCondition(x=> x.PurchaseRequestItemId == purchasereqitemId.Id);
                var bidCreator = requester.FirstOrDefault();
                var user = await _userManager.FindByIdAsync(bidCreator.CreatedBy);
                _ = Task.Run(() => SendBIDApprovedEmail(user.FullName ?? "User", user.Email));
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
        [HttpPost("send-to-vendorApprovers")]
        public async Task<IActionResult> Approve(VendorApproversDto request)
        {
            await _vendorProposalApprovalService.AddVendorProposalApprovers(request.PurchaseRequestId, request.Approvers);
            var emails = new List<string>();
            foreach (var approver in request.Approvers)
            {
                var approverEmail = _userManager.Users.FirstOrDefault(x => x.Id == approver);
                emails.Add(approverEmail.Email);
            }
            _ = Task.Run(() => SendBIDApproversEmail(emails));
            return Ok(new ApiResponse() { Data = "Added to Vendor Proposal Approvers successfully." });
        }
        private async Task SendBIDApproversEmail(List<string> emails)
        {
            var subject = "Bid Comparison Analysis Sheet Submission";
            var body = $@"
            <html>
            <body>
                <p>Dear Recipient,</p>
                <p>This is to inform you that Bid Comparison Analysis Sheet has been submitted. Please review it and take the necessary action.</p>
                <p><a href='{_configuration["EmailSettings:FrontEndApplicationUrl"]}'>Click here to login</a></p>
                <p>Thank you.</p>
            </body>
            </html>";
            var message = new Message(emails, subject, body, null);

            await _emailSender.SendEmailAsync(message);
        }
        private async Task SendBIDRejectEmail(string user, string email)
        {
            var subject = "Bid Comparison Analysis Sheet Rejection";
            var body = $@"
            <html>
            <body>
                <p>Dear {user},</p>
                <p>This is to inform you that your Bid Comparison Analysis Sheet has been rejected.</p>
                <p><a href='{_configuration["EmailSettings:FrontEndApplicationUrl"]}'>Click here to login</a></p>
                <p>Thank you</p>
                <p></p>
            </body>
            </html>";
            var message = new Message(new List<string> { email }, subject, body, null);

            await _emailSender.SendEmailAsync(message);
        }
        private async Task SendBIDApprovedEmail(string user, string email)
        {
            var subject = "Bid Comparison Analysis Sheet Approval";
            var body = $@"
            <html>
            <body>
                <p>Dear {user},</p>
                <p>This is to inform you that your Bid Comparison Analysis Sheet has been approved.</p>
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
