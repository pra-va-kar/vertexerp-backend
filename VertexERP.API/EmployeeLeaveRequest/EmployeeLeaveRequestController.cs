using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.API.Accounts;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Enum;
using VertexERP.Service.EmployeeLeaveRequest;
using VertexERP.Service.EmployeeService;

namespace VertexERP.API.EmployeeLeaveRequest
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class EmployeeLeaveRequestController : Controller
    {
        private readonly IEmployeeLeaveRequestService _leaveRequestService;
        private readonly IEmployeeService _employeeService;
        public EmployeeLeaveRequestController(IEmployeeLeaveRequestService leaveRequestService, IEmployeeService employeeService)
        {
            _leaveRequestService = leaveRequestService;
            _employeeService = employeeService;
        }

        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.EmployeeLeaves)]
        public async Task<IActionResult> RequestLeave([FromForm] EmployeeLeaveRequestDto employeeLeaveRequestDto)
        {
            var errors = new List<string>();
            var userId = User.FindFirst("Id");
            if (userId == null)
            {
                errors.Add("User not found.");
                return Unauthorized(new ApiResponse(null, errors, HttpStatusCode.Unauthorized));
            }
            if (employeeLeaveRequestDto.IsHalfDay == true && employeeLeaveRequestDto.HalfDayType == null)
            {
                errors.Add("HalfDayType is required.");
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            // For half-day leave, only one date is allowed
            if (employeeLeaveRequestDto.IsHalfDay == true && employeeLeaveRequestDto.LeaveDates.Count > 1)
            {
                errors.Add("For a half-day leave, only one date can be selected.");
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            employeeLeaveRequestDto.UserId = userId.Value;
            await _leaveRequestService.RequestLeave(employeeLeaveRequestDto, errors);
            if (errors.Any())
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse("Leave Request has been created.", null, HttpStatusCode.OK));
        }

        [HttpGet("{leaveRequestId}")]
        public async Task<IActionResult> GetLeaveRequest(int leaveRequestId)
        {
            var leaveRequest = await _leaveRequestService.EmployeeLeaveRequestDto(leaveRequestId);
            if (leaveRequest == null)
            {
                return NotFound(new ApiResponse(null, new List<string> { "Leave request not found." }, HttpStatusCode.NotFound));
            }
            return Ok(new ApiResponse(leaveRequest, null, HttpStatusCode.OK));
        }

        [HttpPatch]
        [HasPermission(VEMSAction.Update, VEMSResource.EmployeeLeaves)]

        public async Task<IActionResult> UpdateStatus(UpdateLeaveRequestDto dto)
        {
            var errors = new List<string>();
            var userId = User.FindFirst("Id");
            if (userId == null)
            {
                errors.Add("User not found.");
                return Unauthorized(new ApiResponse(null, errors, HttpStatusCode.Unauthorized));
            }
            if(dto.TargetStatus == LeaveStatus.Cancelled || dto.TargetStatus == LeaveStatus.Edited)
            {
                errors.Add("Invalid target status.");
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            await _leaveRequestService.UpdateLeaveRequest(dto.LeaveRequestId, userId.Value, dto.TargetStatus, dto.Remarks, errors, dto.RedirectingUrl);
            if (errors.Any())
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse($"Leave Request has been {dto.TargetStatus}.", null, HttpStatusCode.OK));
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllLeaveRequests(
            [FromQuery] QueryParamsRequestDto requestDto,
            [FromQuery] LeaveStatus? leaveStatus,
            [FromQuery] DateTime? date)
        {
            var leaveRequests = await _leaveRequestService.GetEmployeeLeavesAsync(
                requestDto.FilterQuery ?? null,
                leaveStatus,
                date,
                requestDto.PageSize ?? 1,
                requestDto.PageCount ?? 10
            );

            var leaveStatusCounts = Enum.GetValues(typeof(LeaveStatus))
                .Cast<LeaveStatus>()
                .ToDictionary(status => status.ToString(), status => 0);

            foreach (var status in leaveRequests.LeaveStatusCounts)
            {
                if (leaveStatusCounts.ContainsKey(status.Key.ToString()))
                {
                    leaveStatusCounts[status.Key.ToString()] = status.Value;
                }
            }

            var response = new
            {
                EmployeeLeaves = leaveRequests.EmployeeDetailResponse,
                TotalCount = leaveRequests.TotalCount,
                LeaveStatusCounts = leaveStatusCounts
            };

            return Ok(new ApiResponse(response, null, HttpStatusCode.OK));
        }

        [HttpGet("leave-balance")]
        public async Task<IActionResult> GetLeaveBalance(int? employeeId)
        {
            var errors = new List<string>();

            var userId = User.FindFirst("Id");
            if (userId == null)
            {
                errors.Add("User not found.");
                return Unauthorized(new ApiResponse(null, errors, HttpStatusCode.Unauthorized));
            }
            if (employeeId == null)
            {
                employeeId = await _employeeService.GetEmployeeIdByUserId(userId.Value);
            }

            var result = await _leaveRequestService.GetLeaveByEmployeeId((int)employeeId, errors);
            if (result == null)
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse(result));
        }

        [HttpGet("leave-history")]
        public async Task<IActionResult> GetLeaveHistory(string? userId, int? pageSize = 10, int? pageCount = 0)
        {
            var errors = new List<string>();

            var loggedInUser = User.FindFirst("Id").Value;
            if (loggedInUser == null)
            {
                errors.Add("User not found.");
                return Unauthorized(new ApiResponse(null, errors, HttpStatusCode.Unauthorized));
            }
            if (userId != null)
            {
                loggedInUser = userId;
            }
            var empId = await _employeeService.GetEmployeeIdByUserId(loggedInUser);
            var result = await _leaveRequestService.
                GetEmployeeLeaveRequestHistoryAsync(errors, loggedInUser, pageSize ?? 10, pageCount ?? 1);
            if (result == null)
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse(result));
        }

        [HttpPost("CancelRequest")]
        [HasPermission(VEMSAction.Cancel, VEMSResource.EmployeeLeaves)]
        public async Task<IActionResult> CancelRequest(CancelLeaveRequestDTO dto)
        {
            try
            {
                var loggedInUserId = User.FindFirst("Id").Value;
                var result = await _leaveRequestService.CancelRequest(dto, loggedInUserId);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse(null, new List<string>(){
                    ex.Message
                }, HttpStatusCode.BadRequest));
            }
        }

        [HttpPut("EditRequest")]
        [HasPermission(VEMSAction.Update, VEMSResource.EmployeeLeaves)]
        public async Task<IActionResult> EditRequest(EditLeaveRequestDTO dto)
        {
            var errors = new List<string>();
            var loggedInUserId = User.FindFirst("Id").Value;
            await _leaveRequestService.EditRequest(dto, loggedInUserId, errors);
            if (errors.Any())
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse("Leave request has been edited successfully."));
        }

        [HttpGet("leave-sheet")]
        public async Task<IActionResult> LeaveSheet(DateOnly? FromDate, DateOnly? ToDate, string? SearchTerm)
        {
            try
            {
                var loggedInUserId = User.FindFirst("Id").Value;
                var response = await _leaveRequestService.GetLeaveSheet(FromDate, ToDate, SearchTerm, loggedInUserId);
                return Ok(new ApiResponse(response));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse(null, new List<string>(){
                    ex.Message
                }, HttpStatusCode.BadRequest));
            }
        }
    }
}
