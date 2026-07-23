using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml.ExternalReferences;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using System.Security.Claims;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Service.Dashboard;

namespace VertexERP.API.Dashboard
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(IDashboardService dashboardService,IHttpContextProvider httpContextProvider, UserManager<ApplicationUser> userManager)
        {
            _dashboardService = dashboardService;
            _httpContextProvider = httpContextProvider;
            _userManager = userManager;
        }

        [HttpGet("DepartmentWiseEmployees")]
        public async Task<IActionResult> DepartmentWiseEmployees()
        {
            try
            {
                var departmentWiseEmployees = await _dashboardService.GetDepartmentWiseEmployees();
                return Ok(new ApiResponse(departmentWiseEmployees));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet("EmployeeCount")]
        public async Task<IActionResult> EmployeeCount()
        {
            try
            {
                var employeeCount = await _dashboardService.GetEmployeeCount();
                return Ok(new ApiResponse(employeeCount));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }

        [HttpGet("DinnerCount")]
        public async Task<IActionResult> DinnerCount()
        {
            try
            {
                var dinnereCount = await _dashboardService.GetDinnerCount();
                return Ok(new ApiResponse(dinnereCount));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }
        [Authorize(Roles = "HR, Manager")]
        [HttpGet("LeaveRequests")]
        public async Task<IActionResult> HrLeaveRequests()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if(role == RoleHelper.HR)
            {
                var hrleaveRequests = await _dashboardService.GetHrLeaveRequests();
                return Ok(new ApiResponse()
                {
                    Data = hrleaveRequests,
                    StatusCode = HttpStatusCode.OK
                });
            }
            var managerleaveRequests = await _dashboardService.GetManagerLeaveRequests();
            return Ok(new ApiResponse()
            {
                Data = managerleaveRequests,
                StatusCode = HttpStatusCode.OK
            });
        }
        [Authorize(Roles = "HR, Manager")]
        [HttpGet("AssetRequests")]
        public async Task<IActionResult> AssetRequests()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = _httpContextProvider.GetCurrentUserId();
            if(userId == null)
            {
                return Unauthorized();
            }
            if (role == RoleHelper.HR)
            {
                var hrAssetsRequest = await _dashboardService.GetHRAssetRequestDashboardDto(userId);
                return Ok(new ApiResponse()
                {
                    Data = hrAssetsRequest,
                    StatusCode = HttpStatusCode.OK
                });
            }
            var managerAssetRequest = await _dashboardService.GetManagerAssetRequestDashboardDto(userId);
            return Ok(new ApiResponse()
            {

                Data = managerAssetRequest,
                StatusCode = HttpStatusCode.OK
            });
        }


        [HttpGet("LeaveCount")]
        public async Task<IActionResult> LeaveCount()
        {
            try
            {
                var leaveCount = await _dashboardService.GetLeaveCount();
                if (leaveCount == null)
                {
                    return Ok(new ApiResponse() { Data= new LeaveDTO() { LeaveCount = 0 }, StatusCode = HttpStatusCode.OK });
                }
                return Ok(new ApiResponse(leaveCount));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }

        [HttpGet("EmployeeTypeCount")]
        public async Task<IActionResult> EmployeeTypeCount()
        {
            try
            {
                var employeeTypes = await _dashboardService.GetEmployeeTypeCount();
                return Ok(new ApiResponse(employeeTypes));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }

        [HttpGet("DateTime")]
        public async Task<IActionResult> DateTime()
        {
            try
            {
                var date = await _dashboardService.GetDateTime();
                return Ok(new ApiResponse(date));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }

        [HttpGet("Attendance")]
        public async Task<IActionResult> Attendance()
        {
            try
            {
                var attendance = await _dashboardService.GetAttendanceCount();
                return Ok(new ApiResponse(attendance));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }

        [Authorize(Roles = "Manager")]
        [HttpGet("PunchInPunchOut")]
        public async Task<IActionResult> PunchInPunchOut()
        {
            try
            {
                var punchInPunchOuts = await _dashboardService.GetPunchInPunchOutDetails();
                return Ok(new ApiResponse(punchInPunchOuts));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }

        [HttpGet("PunchInPunchOutTime")]
        public async Task<IActionResult> PunchInPunchOutTime()
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                var punchInPunchOutTimes = await _dashboardService.GetPunchInPunchOutTime(loggedInUserId);
                return Ok(new ApiResponse(punchInPunchOutTimes));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
         
        }
        [HttpGet("DesignationWiseEmployees")]
        public async Task<IActionResult> DesignationWiseEmployees()
        {
            try
            {
                var designationWiseEmployees = await _dashboardService.GetDesignationWiseEmployees();
                return Ok(new ApiResponse(designationWiseEmployees));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }
    }
}
