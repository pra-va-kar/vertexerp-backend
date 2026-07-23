using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Service.AppModule;

namespace VertexERP.Controllers
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionController(IAppModuleService _appModuleService) : ControllerBase
    {
        [HasPermission(VEMSAction.View, VEMSResource.AppPermissions)]
        [HttpGet("get-rolewise-module-permission")]
        public async Task<IActionResult> GetModuleWiseRoleBasedPermissions()
        {
            var loggedInUserId = User.FindFirst("Id")?.Value;
            var result = await _appModuleService.GetModuleBaseRoleWisePermission(loggedInUserId);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("add-role-permissions")]
        [HasPermission(VEMSAction.Create, VEMSResource.AppPermissions)]
        public async Task<IActionResult> AddModuleBasedRoleWisePermission(List<AddModulePermissionDTO> dtoList)
        {
            var result = await _appModuleService.AddModuleBasedRolePermissions(dtoList);
            return Ok(new ApiResponse(result));
        }
    }
}
