using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.Common.Response;
using VertexERP.Service.LeaveManagement;

namespace VertexERP.API.LeaveManagement
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveManagementService _leaveManagementService;

        public LeaveController(ILeaveManagementService leaveManagementService)
        {
            _leaveManagementService = leaveManagementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _leaveManagementService.GetAll();
            return Ok(new ApiResponse(result));
        }

        [HttpGet("Id")]

        public async Task<IActionResult> Get(int fiscalYearId)
        {
            var result = await _leaveManagementService.GetById(fiscalYearId);
            if(result == null)
            {
                return BadRequest(new ApiResponse(null, new List<string> {"Data not Found."}, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse(result));
        }

        [HttpPost]
        public async Task<IActionResult> CreateLeaveAllocations([FromBody] CreateLeaveAllocationDTO request)
        {
            if (request == null || request.LeaveAllocations == null || !request.LeaveAllocations.Any())
            {
                return BadRequest("Invalid data.");
            }
            var errors = new List<string>();
            var loggedInUserId = User.FindFirst("id")?.Value;
            var result = await _leaveManagementService.CreateOrEdit(request, loggedInUserId, errors);

            if (errors.Any())
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse(result));
        }
    }
}
