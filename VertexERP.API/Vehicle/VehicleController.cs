using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.Common.Response;
using VertexERP.Service.Vehicle;

namespace VertexERP.API.Vehicle
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VehicleController : ControllerBase
    {
        private readonly IVehicleService _vehicleService;

        public VehicleController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        [HttpPost("AddEdit")]
        [Authorize(Roles = "HR")]
        public async Task<IActionResult> CreateOrEdit(VehicleDTO vehicleDTO)
        {
            List<string> errors = new List<string>();
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                var result = await _vehicleService.AddOrEdit(vehicleDTO, loggedInUserId,errors);
                if(errors.Count() > 0)
                {
                    return BadRequest(new ApiResponse()
                    {
                        Errors = errors,
                        StatusCode = HttpStatusCode.BadRequest
                    });
                }
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors.Count() > 0 ? errors : new List<string> { ex.Message } }); ;
            }
        }

        [HttpDelete]
        [Authorize(Roles = "HR")]
        public async Task<IActionResult> Delete(int Id)
        {
            try
            {
                var vehicle = await _vehicleService.Delete(Id);
                return Ok(new ApiResponse(vehicle));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _vehicleService.GetAll();
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }
    }
}
