using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Service.Workshift;

namespace VertexERP.API.Workshifts
{
    [Authorize]
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    public class WorkshiftController : ControllerBase
    {
        private readonly IWorkshiftService _workshiftService;
        public WorkshiftController(IWorkshiftService workshiftService)
        {
            _workshiftService = workshiftService;
        }

        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.Workshifts)]
        public async Task<IActionResult> CreateWorkshift([FromForm] WorkshiftDto workshiftDto)
        {
            var errors = new List<string>();
            await _workshiftService.CreateWorkshift(workshiftDto, errors);

            if (errors.Any())
                return BadRequest(new ApiResponse()
                {

                    Errors = errors,
                    StatusCode = System.Net.HttpStatusCode.BadRequest
                });

            return Ok(new ApiResponse()
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = "Successfully created workshift"
            });
        }

        [HttpDelete]
        [Route("{id}")]
        [HasPermission(VEMSAction.Delete, VEMSResource.Workshifts)]
        public async Task<IActionResult> DeleteWorkshift(int id)
        {
            var errors = new List<string>();
            await _workshiftService.DeleteWorkshift(id, errors);

            if (errors.Any())
                return BadRequest(new ApiResponse()
                {

                    Errors = errors,
                    StatusCode = System.Net.HttpStatusCode.BadRequest
                });

            return Ok(new ApiResponse()
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = "Successfully deleted workshift"
            });
        }
        
        [HttpPut]
        [Route("{id}")]
        [HasPermission(VEMSAction.Update, VEMSResource.Workshifts)]
        public async Task<IActionResult> UpdateWorkshift(int id, [FromForm] UpdateWorkshiftDto workshiftDto)
        {
            var errors = new List<string>();
            await _workshiftService.UpdateWorkshift(id, workshiftDto, errors);

            if (errors.Any())
                return BadRequest(new ApiResponse()
                {

                    Errors = errors,
                    StatusCode = System.Net.HttpStatusCode.BadRequest
                });

            return Ok(new ApiResponse()
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = "Successfully updated workshift"
            });
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetWorkshift(int id)
        {
            var errors = new List<string>();
            var workshift = await _workshiftService.GetWorkshift(id, errors);

            if (errors.Any())
                return NotFound(new ApiResponse()
                {

                    Errors = errors,
                    StatusCode = System.Net.HttpStatusCode.NotFound

                });

            return Ok(new ApiResponse() {
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = workshift
            });
        }

        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetWorkshifts()
        {
            var errors = new List<string>();
            var workshifts = await _workshiftService.GetWorkshifts(errors);

            if (errors.Any())
                return BadRequest(new ApiResponse()
                {

                    Errors = errors,
                    StatusCode = System.Net.HttpStatusCode.BadRequest
                });

            return Ok(new ApiResponse()
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = workshifts
            });
        }
    }
}
