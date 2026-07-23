using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.Common.Response;
using VertexERP.Service.LeaveManagement;

namespace VertexERP.API.LeaveType
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveTypeController : ControllerBase
    {
        private readonly ILeaveTypeService _leaveTypeService;

        public LeaveTypeController(ILeaveTypeService leaveTypeService)
        {
            _leaveTypeService = leaveTypeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _leaveTypeService.GetAll();
            return Ok(new ApiResponse(result));
        }
    }
}
