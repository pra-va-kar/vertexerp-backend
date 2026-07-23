using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;
using VertexERP.Service.AttendanceRequest;

namespace VertexERP.API.AttendanceRequest
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceRequestController : ControllerBase
    {
        private readonly IAttendanceRequestService _attendanceRequestService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextProvider _httpContextProvider;

        public AttendanceRequestController(IAttendanceRequestService attendanceRequestService,
            UserManager<ApplicationUser> userManager,
            IHttpContextProvider httpContextProvider)
        {
            _attendanceRequestService = attendanceRequestService;
            _userManager = userManager;
            _httpContextProvider = httpContextProvider;
        }

        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.AttendanceRequests)]
        public async Task<IActionResult> AttendanceAdjustmentRequest([FromBody] AttendanceRequestDTO attendanceRequest)
        {
            try
            {
                DateOnly currentDate = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
                if (attendanceRequest.Date < currentDate.AddDays(-10))
                {
                    throw new Exception("Attendance adjustment request can only be made for past 10 days.");
                }
                if (attendanceRequest.Date >= currentDate)
                {
                    throw new Exception("Cannot select today or future date.");
                }
                if (attendanceRequest.PunchOutTime < attendanceRequest.PunchInTime)
                {
                    throw new Exception("PunchOut Time cannot be less than the PunchIn Time.");
                }
                var user = await _userManager.FindByIdAsync(_httpContextProvider.GetCurrentUserId());
                var result = await _attendanceRequestService.RequestAttendanceAdjustment(attendanceRequest, user.Id);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet("{requestId}")]
        [HasPermission(VEMSAction.View, VEMSResource.AttendanceRequests)]
        public async Task<IActionResult> GetAttendanceRequests(int requestId)
        {
            try
            {
                var result = await _attendanceRequestService.GetAttendanceRequestDetails(requestId);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPatch]
        [HasPermission(VEMSAction.Update, VEMSResource.AttendanceRequests)]
        public async Task<IActionResult> AttendanceRequestApproval(AttendanceRequestApprovalDTO approvalDTO)
        {
            try
            {
                if (approvalDTO.Status == Domain.Enum.AttendanceAdjustmentStatus.Approved || approvalDTO.Status == Domain.Enum.AttendanceAdjustmentStatus.Rejected)
                {
                    var user = await _userManager.FindByIdAsync(_httpContextProvider.GetCurrentUserId());
                    var result = await _attendanceRequestService.AttendanceRequestApproval(approvalDTO, user.Id);
                    return Ok(new ApiResponse(result));
                }
                throw new Exception("Only approve or reject action can be performed.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet("my-requests")]
        [HasPermission(VEMSAction.View, VEMSResource.AttendanceRequests)]
        public async Task<IActionResult> FilterMyRequests([FromQuery] BaseFilter filter, [FromQuery] int? status = null)
        {
            try
            {
                var pageRequests = await _attendanceRequestService.FilterMyRequest(filter, status);
                return Ok(new ApiResponse() { Data = pageRequests });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet("my-approvals")]
        [HasPermission(VEMSAction.View, VEMSResource.AttendanceRequests)]
        public async Task<IActionResult> FilterMyApprovals([FromQuery] BaseFilter filter, [FromQuery] int? status = null)
        {
            try
            {
                var pageRequests = await _attendanceRequestService.FilterMyApprovals(filter, status);
                return Ok(new ApiResponse() { Data = pageRequests });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPut("cancel-request")]
        [HasPermission(VEMSAction.Cancel, VEMSResource.AttendanceRequests)]
        public async Task<IActionResult> CancelAttendanceRequest([Required] int RequestId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(_httpContextProvider.GetCurrentUserId());
                var result = await _attendanceRequestService.CancelAttendanceRequest(RequestId, user.Id);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }
    }
}
