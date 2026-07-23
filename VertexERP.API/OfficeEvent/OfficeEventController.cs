using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Service.OfficeEvents;

namespace VertexERP.API.OfficeEvent
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class OfficeEventController : ControllerBase
    {
        private readonly IOfficeEventService _officeEventService;

        public OfficeEventController(IOfficeEventService officeEventService)
        {
            _officeEventService = officeEventService;
        }

        [HasPermission(VEMSAction.View, VEMSResource.OfficeEvent)]
        [HttpGet]
        public async Task<IActionResult> GetOfficeEvents()
        {
            try
            {
                var result = await _officeEventService.GetOfficeEvents();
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
                    Errors = new List<string> { ex.Message },
                    StatusCode = System.Net.HttpStatusCode.InternalServerError
                });
            }
        }

        [HasPermission(VEMSAction.Create, VEMSResource.OfficeEvent)]
        [HttpPost]
        public async Task<IActionResult> AddOrEditOfficeEvent([FromBody] List<OfficeEventDto> officeEventDtos)
        {
            List<string> errors = new List<string>();
            await _officeEventService.AddOrEditOfficeEvent(officeEventDtos, errors);
            if(errors.Count > 0)
            {
                return BadRequest(new ApiResponse()
                {
                    Data = null,
                    Errors = errors,
                    StatusCode=System.Net.HttpStatusCode.BadRequest
                });
            }

            return Ok(new ApiResponse()
            {
                Data = "Successfully Added Office Events",
                StatusCode = System.Net.HttpStatusCode.OK,
            });
        }

        [HasPermission(VEMSAction.Delete, VEMSResource.OfficeEvent)]
        [HttpDelete]
        public async Task<IActionResult> DeleteOfficeEvent([FromQuery] DateOnly date)
        {
            List<string> errors = new List<string>();
            await _officeEventService.DeleteOfficeEvent(date, errors);
            
            if(errors.Count > 0)
            {
                return BadRequest(new ApiResponse()
                {
                    Data = null,
                    Errors = errors,
                    StatusCode= System.Net.HttpStatusCode.BadRequest,
                });
            }
            return Ok(new ApiResponse()
            {
                Data = "Successfully Removed Office Events",
                StatusCode = System.Net.HttpStatusCode.OK,
            });
        }
    }
}
