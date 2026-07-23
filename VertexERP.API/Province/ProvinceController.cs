using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.Common.Response;
using VertexERP.Service.Province;

namespace VertexERP.API.Province
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    public class ProvinceController : ControllerBase
    {
        private readonly IProvinceService _provinceService;

        public ProvinceController(IProvinceService provinceService)
        {
            _provinceService = provinceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? Searchterm)
        {
            var provinces = await _provinceService.FilterProvince(Searchterm);
            return Ok(new ApiResponse(provinces, null, HttpStatusCode.OK));
        }
    }
}
