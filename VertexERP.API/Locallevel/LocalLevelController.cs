using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.Common.Response;
using VertexERP.Service.LocalLevel;

namespace VertexERP.API.Locallevel
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    public class LocalLevelController : ControllerBase
    {
        private readonly ILocalLevelService _localLevelService;

        public LocalLevelController(ILocalLevelService localLevelService)
        {
            _localLevelService = localLevelService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? DistrictId, string? Searchterm)
        {
            var locallevels = await _localLevelService.FilterLocalLevels(DistrictId, Searchterm);
            if (locallevels.Count == 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Data not found." } });
            }
            return Ok(locallevels);
        }
    }
}
