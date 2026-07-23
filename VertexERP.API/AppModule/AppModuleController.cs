using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Repositories;
using VertexERP.Service.AppModule;

namespace VertexERP.API.AppModule
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    public class AppModuleController(IAppModuleService _appModuleService) : ControllerBase
    {
        [HasPermission(VEMSAction.View, VEMSResource.AppModules)]
        [HttpGet("get-modules")]
        public async Task<IActionResult> GetModules()
        {
            var result = await _appModuleService.GetModules();
            return Ok(new ApiResponse(result));
        }

        [HasPermission(VEMSAction.Create, VEMSResource.AppModules)]
        [HttpPost("add-modules")]
        public async Task<IActionResult> AddModule([FromBody] List<AddModuleDTO> dto)
        {
            var result = (await _appModuleService.AddModules(dto));
            return Ok(new ApiResponse(result));
        }

        [HasPermission(VEMSAction.Delete, VEMSResource.AppModules)]
        [HttpPost("deactivate-modules")]
        public async Task<IActionResult> DeactiveModule([FromBody] List<AddModuleDTO> dto)
        {
            var result = (await _appModuleService.DeactivateModules(dto));
            return Ok(new ApiResponse(result));
        }
    }
}
