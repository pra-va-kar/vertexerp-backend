using System.ComponentModel.DataAnnotations;
using System.Net;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.Asset;
using VertexERP.Service.AssetBalance;
using VertexERP.Service.AssetRequest;
using VertexERP.Service.EmailService;
using static VertexERP.Common.Attributes.AssetHelper;

namespace VertexERP.API.AssetRequest
{
    [SwaggerTag("Inventory")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AssetRequestController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IMapper _mapper;
        private readonly IAssetService _assetService;
        private readonly IAssetRequestService _assetRequestService;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IAssetBalanceService _assetBalanceService;
        private readonly IEmailSender _emailSender;
        private readonly IAssetRequestRepository _assetRequestRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IConfiguration _configuration;
        private readonly EmailConfiguration _emailConfig;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ISupervisorRepository _supervisorRepository;

        public AssetRequestController(Serilog.ILogger logger,
            IHttpContextProvider httpContextProvider,
            IMapper mapper, IAssetService assetService,
            IAssetRequestService assetRequestService,
            UserManager<ApplicationUser> userManager,
            IAssetBalanceService assetBalanceService,
            ISupervisorRepository supervisorRepository,
            IEmailSender emailSender,
            IEmployeeRepository employeeRepository,
            IAssetRequestRepository assetRequestRepository, IAssetRepository assetRepository, IConfiguration configuration,
            EmailConfiguration emailConfig)
        {
            _logger = logger;
            _httpContextProvider = httpContextProvider;
            _mapper = mapper;
            _supervisorRepository = supervisorRepository;
            _assetService = assetService;
            _assetRequestService = assetRequestService;
            this.userManager = userManager;
            _assetBalanceService = assetBalanceService;
            _emailSender = emailSender;
            _assetRequestRepository = assetRequestRepository;
            _assetRepository = assetRepository;
            _configuration = configuration;
            _emailConfig = emailConfig;
            _employeeRepository = employeeRepository;
        }

        [HttpGet("my-requests")]
        [HasPermission(VEMSAction.View, VEMSResource.AssetRequests)]
        public async Task<IActionResult> FilterMyRequests([FromQuery] BaseFilter filter, [FromQuery] int? status = null)
        {
            var pagedAssets = await _assetRequestService.FilterMyRequest(filter, status);
            return Ok(new ApiResponse() { Data = pagedAssets });
        }

        [HttpGet("my-approvals")]
        [HasPermission(VEMSAction.View, VEMSResource.AssetRequests)]
        public async Task<IActionResult> FilterMyApprovals([FromQuery] BaseFilter filter, [FromQuery] int? status = null)
        {
            var pagedAssets = await _assetRequestService.FilterMyApprovals(filter, status);
            return Ok(new ApiResponse() { Data = pagedAssets });
        }

        [HttpPost("create")]
        [HasPermission(VEMSAction.View, VEMSResource.AssetRequests)]
        public async Task<IActionResult> Create([FromBody] AssetRequestDto request)
        {
            var errors = new List<string>();
            try
            {
                await Validate(request, errors);
                var loggedinUser = await userManager.Users.FirstOrDefaultAsync(x => x.Id == _httpContextProvider.GetCurrentUserId());
                var employee = await (await _employeeRepository.FindByCondition(x => x.UserId == loggedinUser.Id)).Include(x => x.User).FirstOrDefaultAsync();
                var supervisor = await (await _supervisorRepository.FindByCondition(x => x.EmployeeId == employee.Id))
                    .FirstOrDefaultAsync();
                var supervisorEmployee = await (await _employeeRepository.FindByCondition(x => x.Id == supervisor.SupervisorId)
                    ).FirstOrDefaultAsync();
                var supervisorUser = await userManager.Users.FirstOrDefaultAsync(x => x.Id == supervisorEmployee.UserId);
                var assetRequest = _mapper.Map<Domain.Entities.AssetRequest>(request);
                if (supervisor == null)
                {
                    var usersInRole = (await userManager.GetUsersInRoleAsync("HR")).Where(x => x.IsActive != false).FirstOrDefault();
                    assetRequest.Approver = usersInRole.Id;
                    supervisorUser = usersInRole;
                    assetRequest.Status = Domain.Enum.AssetRequestStatus.Forwarded;
                }
                else
                {
                    assetRequest.Approver = supervisorUser.Id;
                }
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                var savedAssetRequest = await _assetRequestService.CreateAssetRequest(assetRequest);
                if (supervisorUser != null)
                {
                    _ = Task.Run(async () => await SendAssetRequestEmail(supervisorUser.Email, savedAssetRequest, employee.User.FullName, request.RedirectingUrl, supervisorUser.FullName, true));
                }
                _ = Task.Run(async () => await SendAssetRequestEmail(employee.User.Email, savedAssetRequest, employee.User.FullName, request.RedirectingUrl, null, false));
                return Ok(new ApiResponse() { Data = _mapper.Map<AssetResponseDto>(savedAssetRequest) });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while requesting inventory." } });
            }

        }

        private async Task SendAssetRequestEmail(string email, Domain.Entities.AssetRequest dto, string employeeName, string url, string? supervisorName, bool IsSupervisor, string status = AssetStatusHelper.Pending)
        {
            var frontEndUrl = _configuration["EmailSettings:FrontEndApplicationUrl"];
            var defaultUrl = frontEndUrl + "#/login";
            var redirectingUrl = frontEndUrl + url;
            var message = new Message(new string[] { email }, "Asset Request Notification", EmailContentHelper.GetEmailForAssetRequest(dto, employeeName, url == null ? defaultUrl : redirectingUrl, supervisorName, IsSupervisor, status), null);
            var emailMessage = _emailSender.BuildEmail(message);
            emailMessage.From.Add(new MailboxAddress("", _emailConfig.From));
            await _emailSender.SendTemplatedEmailAsync(emailMessage);
        }

        [HttpPut("edit")]
        [HasPermission(VEMSAction.Update, VEMSResource.AssetRequests)]
        public async Task<IActionResult> Edit([FromBody] EditAssetRequestDto request)
        {
            var errors = new List<string>();
            try
            {
                if (!ModelState.IsValid)
                {
                    errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                }
                var user = await userManager.FindByIdAsync(_httpContextProvider.GetCurrentUserId());
                if (user == null) errors.Add("User not found.");
                var approver = await userManager.FindByIdAsync(request.Approver);
                if (approver == null) errors.Add("Invalid Approver.");
                var role = await userManager.GetRolesAsync(approver);
                if (role.Contains("User")) errors.Add("User can't be assigned as new approver.");
                var asset = await _assetService.Find(request.AssetId);
                var assetrequest = await _assetRequestRepository.GetById(request.Id);
                if (asset.IsDeleted) errors.Add("Invalid Asset.");

                var availableBalance = await _assetBalanceService.GetBalance(request.AssetId);
                if (request.Quantity > availableBalance.Balance) errors.Add($"Only {availableBalance.Balance} Quantity is available.");


                var currentUserDetails = await userManager.Users.FirstOrDefaultAsync(x => x.Id == _httpContextProvider.GetCurrentUserId());
                var assetRequester = await userManager.Users.FirstOrDefaultAsync(x => x.Id == assetrequest.CreatedBy);
                var userRoles = await userManager.GetRolesAsync(currentUserDetails);
                bool isAdminOrManager = userRoles.Contains("Admin") || userRoles.Contains("HR");
                bool isUser = userRoles.Contains("User");
                if (isUser)
                {
                    if (request.Quantity != assetrequest.RequestedQuantity) { errors.Add($"Quantity cannot be edited as it has been edited by approver!"); }
                }
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                var savedAssetRequest = await _assetRequestService.EditAssetRequest(request, isAdminOrManager);

                var assetApprover = await userManager.Users.FirstOrDefaultAsync(x => x.Id == request.Approver);


                if (approver != null && assetrequest.Approver == currentUserDetails.Id)
                {
                    _ = Task.Run(() => SendAssetRequestEmail(approver.Email, savedAssetRequest, assetRequester.FullName, request.RedirectionUrl, approver.FullName, true, AssetStatusHelper.Edited));
                }
                else if (approver != null)
                {
                    _ = Task.Run(() => SendAssetRequestEmail(assetRequester.Email, savedAssetRequest, assetRequester.FullName, request.RedirectionUrl, null, false, AssetStatusHelper.Edited));
                }

                return Ok(new ApiResponse() { Data = _mapper.Map<AssetResponseDto>(savedAssetRequest) });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while requesting inventory." } });

            }
        }

        [HttpPost("Cancel")]
        [HasPermission(VEMSAction.Cancel, VEMSResource.AssetRequests)]
        public async Task<IActionResult> Cancel(CancelAssetRequestDto cancelRequest)
        {
            try
            {
                var requestedAsset = (await _assetRequestRepository.FindByCondition(ar => ar.Id == cancelRequest.AssetRequestId)).Include(ar => ar.Asset).FirstOrDefault();
                var user = await userManager.FindByIdAsync(requestedAsset.RequestedBy);
                if (user == null) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "The requested user can't be found." } });
                var email = user.Email;
                var supervisor = await userManager.FindByIdAsync(requestedAsset.Approver);
                if (supervisor == null) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "The requested user can't be found." } });

                await _assetRequestService.CancelAssetRequest(cancelRequest.AssetRequestId, cancelRequest.Remarks);
                _ = Task.Run(() => SendAssetRequestEmail(email, requestedAsset, user.FullName, cancelRequest.RedirectingUrl, null, false, AssetStatusHelper.Cancelled));
                _ = Task.Run(() => SendAssetRequestEmail(supervisor.Email, requestedAsset, user.FullName, cancelRequest.RedirectingUrl, supervisor.FullName, true, AssetStatusHelper.Cancelled));


                return Ok(new ApiResponse() { Data = "Request cancelled successfully." });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while cancelling request." } });

            }
        }

        [HttpPut("Reject")]
        [HasPermission(VEMSAction.Update, VEMSResource.AssetRequests)]
        public async Task<IActionResult> Reject(RejectAssetRequestDto rejectRequest)
        {
            try
            {
                var requestedAsset = (await _assetRequestRepository.FindByCondition(ar => ar.Id == rejectRequest.AssetRequestId)).Include(ar => ar.Asset).FirstOrDefault();
                var user = await userManager.FindByIdAsync(requestedAsset.RequestedBy);
                if (user == null) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "The requested user can't be found." } });
                var email = user.Email;
                await _assetRequestService.RejectAssetRequest(rejectRequest.AssetRequestId, rejectRequest.RejectRemarks);
                _ = Task.Run(async () => await SendAssetRequestEmail(email, requestedAsset, user.FullName, rejectRequest.RedirectingUrl, null, false, AssetStatusHelper.Rejected));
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

        [HttpPut("Forward")]
        [HasPermission(VEMSAction.Update, VEMSResource.AssetRequests)]
        public async Task<IActionResult> Forward(ForwardRequestDto forwardRequestDto)
        {
            try
            {
                var approver = (await userManager.GetUsersInRoleAsync("HR")).Where(x => x.IsActive != false).FirstOrDefault();
                if (approver == null) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "New Approver can't be found." } });
                var requester = await _assetRequestService.GetRequestAssetById(forwardRequestDto.AssetRequestId);
                var user = await userManager.FindByIdAsync(requester.RequestedBy);
                if (user == null || user?.IsActive == false) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "User is Inactive. You can only reject the request." } });
                var role = await userManager.GetRolesAsync(approver);
                if (role.Contains("User")) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "User can't be assigned as new approver." } });
                var forwardedBy = await userManager.FindByIdAsync(_httpContextProvider.GetCurrentUserId());
                var forwardedByName = forwardedBy.FullName;
                var forwarder = approver.FullName;
                var email = approver.Email;
                var assetRequestDetails = await _assetRequestRepository.GetById(forwardRequestDto.AssetRequestId);
                var assetDetails = await _assetRepository.GetById(assetRequestDetails.AssetId);
                _ = Task.Run(async () => await SendAssetRequestEmail(approver.Email, assetRequestDetails, user.FullName, forwardRequestDto.RedirectingUrl, approver.FullName, true, AssetStatusHelper.Forwarded));
                _ = Task.Run(async () => await SendAssetRequestEmail(user.Email, assetRequestDetails, user.FullName, forwardRequestDto.RedirectingUrl, null, false, AssetStatusHelper.Forwarded));
                await _assetRequestService.ForwardAssetRequest(forwardRequestDto.AssetRequestId, approver.Id, forwardRequestDto.ForwardRemarks);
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

        [HttpPut("Approve")]
        [HasPermission(VEMSAction.Update, VEMSResource.AssetRequests)]
        public async Task<IActionResult> Approve(ApproveAssetRequestDto request)
        {
            try
            {
                var requester = await _assetRequestService.GetRequestAssetById(request.AssetRequestId);
                var user = await userManager.FindByIdAsync(requester.RequestedBy);
                if (user == null || user?.IsActive == false) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "User is Inactive. You can only reject the request." } });
                var email = user.Email;
                await _assetRequestService.ApproveAssetRequest(request.AssetRequestId, request.ApproveRemarks);
                var assetRequestDetails = await _assetRequestRepository.GetById(request.AssetRequestId);
                var assetDetails = await _assetRepository.GetById(assetRequestDetails.AssetId);
                var assetName = assetDetails.Name;
                var quantity = assetRequestDetails.Quantity;
                var remarks = request.ApproveRemarks;
                _ = Task.Run(async () => await SendAssetRequestEmail(email, assetRequestDetails, user.FullName, request.RedirectingUrl, null, false, AssetStatusHelper.Approved));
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

        [HttpGet("{assetRequestId}")]
        [HasPermission(VEMSAction.View, VEMSResource.AssetRequests)]
        public async Task<IActionResult> GetAssetDetailById(int assetRequestId)
        {
            List<string> errors = new List<string>();
            var assetRequestDetail = await _assetRequestService.GetRequestDetailById(assetRequestId, errors);
            if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
            return Ok(new ApiResponse() { Data = assetRequestDetail, StatusCode = HttpStatusCode.OK });
        }

        [HttpGet("all-requests")]
        [Authorize]
        [HasPermission(VEMSAction.View, VEMSResource.AssetRequests)]
        public async Task<IActionResult> AllRequests([FromQuery] BaseFilter filter, [FromQuery] string? userId = null, [FromQuery] int? status = null)
        {
            var loggedInUserId = _httpContextProvider.GetCurrentUserId();

            var role = await userManager.GetRolesAsync(await userManager.FindByIdAsync(loggedInUserId));
            if(role.FirstOrDefault() == "HR")
            {
                var pagedAssets = await _assetRequestService.FilterAllRequest(filter, userId, status);
                return Ok(new ApiResponse() { Data = pagedAssets });
            }
            else
            {
                var pagedAssets = await _assetRequestService.FilterAllRequest(filter, loggedInUserId, status);
                return Ok(new ApiResponse() { Data = pagedAssets });
            }
        }

        private async Task Validate(AssetRequestDto request, List<string> errors)
        {
            var loggedinUser = await userManager.Users.FirstOrDefaultAsync(x => x.Id == _httpContextProvider.GetCurrentUserId());
            var asset = await _assetService.Find(request.AssetId);
            if (asset.IsDeleted) errors.Add("Invalid Asset.");

            var availableBalance = await _assetBalanceService.GetBalance(request.AssetId);
            if (request.Quantity > availableBalance.Balance) errors.Add($"Only {availableBalance.Balance} Quantity is available.");
        }
        [HttpPost("manual-assign")]
        [HasPermission(VEMSAction.Create, VEMSResource.AssetRequests)]
        public async Task<IActionResult> ManualAssign([FromBody] AssignAssetDto request)
        {
            var errors = new List<string>();
            try
            {
                await _assetRequestService.AssignAsset(request, errors);
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                return Ok(new ApiResponse() { Data = "Assigned successfully." });

            }
            catch (Exception e)
            {
                return BadRequest(new ApiResponse() { Errors = new List<string> { e.Message } , StatusCode = HttpStatusCode.BadRequest});
            }
        }
    }
}
