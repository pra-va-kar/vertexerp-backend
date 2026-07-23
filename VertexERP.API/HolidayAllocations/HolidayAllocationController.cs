using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.Common.Response;
using VertexERP.Service.HolidayAllocations;

namespace VertexERP.API.HolidayAllocations
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class HolidayAllocationController : ControllerBase
    {
        private readonly IHolidayAllocationService _holidayAllocationService;

        public HolidayAllocationController(IHolidayAllocationService holidayAllocationService)
        {
            _holidayAllocationService = holidayAllocationService;
        }
        [HttpGet]
        public async Task<IActionResult> GetHolidayAllocationsAndOfficeEvents()
        {
            try
            {
                var result = await _holidayAllocationService.GetHolidayAllocationsAndOfficeEvents();
                return Ok(new ApiResponse()
                {
                    Data = result,
                    Errors = null,
                    StatusCode = System.Net.HttpStatusCode.OK
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse()
                {
                    Data = null,
                    Errors = new List<string>() { ex.Message },
                    StatusCode = System.Net.HttpStatusCode.InternalServerError
                });
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddHolidayAllocation([FromBody] List<HolidayAllocationDto> holidayAllocationDtos)
        {
            List<string> errors = new List<string>();
            await _holidayAllocationService.AddHolidayAllocation(holidayAllocationDtos, errors);
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse()
                {
                    Data = null,
                    Errors = errors,
                    StatusCode = System.Net.HttpStatusCode.BadRequest
                });
            }
            return Ok(new ApiResponse()
            {
                Data = "Successfully Added Holidays",
                StatusCode = System.Net.HttpStatusCode.Created,
            });
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteHolidayAllocation([FromQuery] DateOnly date)
        {
            List<string> errors = new List<string>();
            await _holidayAllocationService.DeleteHolidayAllocation(date, errors);
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse()
                {
                    Data = null,
                    Errors = errors,
                    StatusCode = System.Net.HttpStatusCode.BadRequest
                });
            }
            return Ok(new ApiResponse()
            {
                Data = "Successfully Removed Holidays",
                StatusCode = System.Net.HttpStatusCode.Created,
            });
        }
        [HttpPatch]
        public async Task<IActionResult> UpdateHolidayAllocation([FromBody] HolidayAllocationUpdateDto dto)
        {
            List<string> errors = new List<string>();
            await _holidayAllocationService.UpdateHolidayAllocation(dto, errors);
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse()
                {
                    Data = null,
                    Errors = errors,
                    StatusCode = System.Net.HttpStatusCode.BadRequest
                });
            }
            return Ok(new ApiResponse()
            {
                Data = "Successfully Updated Holidays",
                StatusCode = System.Net.HttpStatusCode.Created,
            });
        }
    }
}
