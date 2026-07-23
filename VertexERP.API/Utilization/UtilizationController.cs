using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Service.Utilization;

namespace VertexERP.API.Utilization
{
    [SwaggerTag("HR")]
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UtilizationController : ControllerBase
    {
        private readonly IUtilizationService _utilizationService;

        public UtilizationController(IUtilizationService utilizationService) 
        {
            _utilizationService = utilizationService;
        }

        [HttpPost("{projectId}")]
        [HasPermission(VEMSAction.Create, VEMSResource.Utilization)]
        public async Task<IActionResult> AssignEmployees(int projectId, List<EmployeeAllocationDto> employeeAllocation, string? redirectionUrl)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            await _utilizationService.AddOrEditEmployees(projectId, employeeAllocation, loggedInUserId, redirectionUrl);
            return Ok(new ApiResponse() { Data = "Employees Assigned to the Project" });
        }

        [HttpGet]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetAssignedEmployees([Required]int projectId)
        {
            var employees = await _utilizationService.GetProjectEmployees(projectId);
            return Ok(new ApiResponse() { Data = employees });
        }

        [HttpPut("remove-employee-utilization")]
        [HasPermission(VEMSAction.Delete, VEMSResource.Utilization)]
        public async Task<IActionResult> RemoveEmployeeFromProject([Required]int projectId, [Required]int employeeId)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            await _utilizationService.RemoveEmployee(projectId, employeeId, loggedInUserId);
            return Ok(new ApiResponse() { Data = "Employee Removed From Project" });
        }

        [HttpGet("view-projects/{employeeId}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetAssignedProjects([Required] int employeeId)
        {
            var projects = await _utilizationService.GetEmployeeProjects(employeeId);
            return Ok(new ApiResponse() { Data = projects });
        }
    }
}
