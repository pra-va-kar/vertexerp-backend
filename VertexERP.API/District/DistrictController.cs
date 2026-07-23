using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.Common.Response;
using VertexERP.Service.District;

namespace VertexERP.API.District
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    
    public class DistrictController : ControllerBase
    {
        private readonly IDistrictService _districtService;

        public DistrictController(IDistrictService districtService)
        {
            _districtService = districtService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? ProvinceId, string? Searchterm = "")
        {
            var districts = await _districtService.FilterDistrict(ProvinceId, Searchterm);
            if(districts.Count == 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Data not found." } });
            }
            return Ok(districts);
        }
    }
}
