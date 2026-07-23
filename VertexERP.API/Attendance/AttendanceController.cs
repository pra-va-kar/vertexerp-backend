using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Accounts;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Service.Attendance;
using VertexERP.Service.EmployeeService;

namespace VertexERP.API.Attendance
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceController : Controller
    {
        private readonly IAttendanceService _attendanceService;
        private readonly IEmployeeService _employeeService;
        private readonly IHostEnvironment _hostingEnvironment;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IConfiguration _configuration;
        TimeZoneInfo nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");

        public AttendanceController(IAttendanceService attendanceService, IEmployeeService employeeService, IHostEnvironment hostingEnvironment, UserManager<ApplicationUser> userManager, IHttpContextProvider httpContextProvider,
            IConfiguration configuration)
        {
            this._attendanceService = attendanceService;
            _employeeService = employeeService;
            _hostingEnvironment = hostingEnvironment;
            _userManager = userManager;
            _httpContextProvider = httpContextProvider;
            _configuration = configuration;
        }

        [HttpPost]
        [HasPermission(VEMSAction.View, VEMSResource.Attendance)]
        public async Task<IActionResult> AddAttendance([FromBody] AttendanceDto? dto)
        {
            var userId = User.FindFirst("Id");
            if (userId == null)
            {
                return Unauthorized(new ApiResponse(null, new List<string> { "Invalid token" }, HttpStatusCode.Unauthorized));
            }
            var errors = new List<string>();

            await _attendanceService.RecordAttendance(userId.Value, dto?.Remarks, errors);

            if (errors.Any())
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse(null, null, HttpStatusCode.OK));
        }
        
        [HttpGet]
        [HasPermission(VEMSAction.View, VEMSResource.Attendance)]
        public async Task<IActionResult> GetAttendance([FromQuery] QueryParamsRequestDto requestDto, [FromQuery] DateOnly? filterDate)
        {
            try
            {
                var userId = User.FindFirst("Id");

                if (userId == null)
                {
                    return Unauthorized(new ApiResponse(null, new List<string> { "Invalid token" }, HttpStatusCode.Unauthorized));
                }
                List<string> errors = new List<string>();
                var empId = await _employeeService.GetEmployeeIdByUserId(userId.Value);
                var employee = await _employeeService.GetEmployeeDetailsAsync(empId, errors);
                if (errors.Any())
                {
                    return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
                }
                DateTime current = DateTime.UtcNow;
                DateTime nepalTime = TimeZoneInfo.ConvertTimeFromUtc(current, nepalTimeZone);
                var date = filterDate ?? DateOnly.FromDateTime(nepalTime.Date);
                var attendance = await _attendanceService.GetEmployeesAttendanceAsync(date, requestDto.FilterQuery, requestDto.PageSize, requestDto.PageCount);
                foreach (var record in attendance.Employees)
                {
                    if (record.EmployeeId == employee.EmployeeId)
                    {
                        record.FullName = $"{record.FullName} ( Me )";
                    }
                }
                attendance.Employees = attendance.Employees
                       .OrderByDescending(record => record.EmployeeId == employee.EmployeeId)
                       .ThenBy(record => record.FullName)
                       .ToList();
                return Ok(new ApiResponse(
                    new Dictionary<string, object>
                    {
                         { "Employees", attendance.Employees },
                         { "TotalCount", attendance.TotalCount }
                    },
                    null,
                    HttpStatusCode.OK
                    ));
            }
            catch (Exception e)
            {
                return BadRequest(new ApiResponse(null, new List<string>(){
                    e.Message
                }, HttpStatusCode.BadRequest));
            }
        }

        
        [HttpGet("Id")]
        [HasPermission(VEMSAction.View, VEMSResource.Attendance)]
        public async Task<IActionResult> GetById([FromQuery][Required] int Id, DateOnly? FromDate, DateOnly? ToDate)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            try
            {
                var result = await _attendanceService.GetById(Id, FromDate, ToDate);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse(null, new List<string>(){
                    ex.Message
                }, HttpStatusCode.BadRequest));
            }
        }

        [HttpPost("ExportAttendancePDF/{employeeId}")]
        [HasPermission(VEMSAction.Export, VEMSResource.Attendance)]
        public async Task<IActionResult> ExportAttendancePDF(int employeeId, DateOnly? FromDate, DateOnly? ToDate)
        {
            try
            {
                List<string> errors = new List<string>();
                var loggedInUserId = User.FindFirst("id")?.Value;
                var loggedInUserDetail = await _userManager.FindByIdAsync(loggedInUserId);
                var employee = await _employeeService.GetEmployeeDetailsAsync(employeeId, errors);
                var user = await _userManager.FindByIdAsync(employee.UserId);
                var role = (await _userManager.GetRolesAsync(loggedInUserDetail)).First();
                if(role == RoleHelper.Employee && loggedInUserId != user.Id)
                {
                    return BadRequest("Cannot download other employees' data.");
                }
                var currentMonth = DateTime.Now.Month;
                if(FromDate == null)
                {
                    FromDate = new DateOnly(DateTime.Now.Year, currentMonth, 1);
                }
                if(ToDate == null)
                {
                    ToDate = DateOnly.FromDateTime(DateTime.Now);
                }
                var attendance = await _attendanceService.GetById(employeeId, FromDate, ToDate);
                var htmlContent = _attendanceService.GenerateHtmlContent(attendance, (DateOnly)FromDate, (DateOnly)ToDate, attendance.AttendanceRecords);
                var pdfBytes = await _attendanceService.GeneratePdfFromExternalApi(htmlContent);

                if (pdfBytes == null)
                {
                    return BadRequest("Failed to generate PDF");
                }

                string fileName = $"AttendanceReport_{employee.FullName}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (ValidationException ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

    }
}
