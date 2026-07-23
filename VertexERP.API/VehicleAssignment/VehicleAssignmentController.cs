using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Service.VehicleAssignment;

namespace VertexERP.API.VehicleAssignment
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VehicleAssignmentController : ControllerBase
    {
        private readonly IVehicleAssignmentService _vehicleAssignmentService;

        public VehicleAssignmentController(IVehicleAssignmentService vehicleAssignmentService)
        {
            _vehicleAssignmentService = vehicleAssignmentService;
        }
        [HttpPost("AddEdit")]
        [HasPermission(VEMSAction.Create, VEMSResource.VehicleAssignment)]
        public async Task<IActionResult> CreateOrEdit(VehicleAssignmentDTO vehicleAssignmentDTO)
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                var result = await _vehicleAssignmentService.AddOrEdit(vehicleAssignmentDTO, loggedInUserId);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }

        [HttpDelete]
        [HasPermission(VEMSAction.Delete, VEMSResource.VehicleAssignment)]
        public async Task<IActionResult> Unassign(int EmployeeId)
        {
            try
            {
                var vehicleAssingment = await _vehicleAssignmentService.Delete(EmployeeId);
                return Ok(new ApiResponse(vehicleAssingment));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int? VehicleId)
        {
            try
            {
                var result = await _vehicleAssignmentService.GetAll(VehicleId);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }

        [HttpGet("UnassignedEmployee")]
        [Authorize(Roles = "HR")]
        public async Task<IActionResult> GetUnassignedEmployee()
        {
            try
            {
                var result = await _vehicleAssignmentService.GetEmployeeWithVehicleUnassigned();
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }
    }
}
