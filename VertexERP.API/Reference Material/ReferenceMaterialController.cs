using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Service.ReferenceMaterial;

namespace VertexERP.API.Interview
{

    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReferenceMaterialController : ControllerBase
    {
        private readonly IReferenceMaterialService _referenceMaterialService;

        public ReferenceMaterialController(IReferenceMaterialService referenceMaterialService)
        {
            _referenceMaterialService = referenceMaterialService;
        }
        [HasPermission(VEMSAction.Create, VEMSResource.ReferenceMaterial)]
        [HttpGet("all")]
        public async Task<IActionResult> Get([FromQuery] string filterQuery = null, int pageSize = 10, int pageCount = 1)
        {
            var userId = User.FindFirst("id")?.Value;
            var data = await _referenceMaterialService.GetAllReferenceMaterialDetailedResponse();
            return Ok(new ApiResponse(data));
        }
        [HasPermission(VEMSAction.Create, VEMSResource.ReferenceMaterial)]
        [HttpPost]
        public async Task<IActionResult> Save(List<ReferenceMaterialDto> materials)
        {
            var userId = User.FindFirst("id")?.Value;
            await _referenceMaterialService.SaveReferenceMaterial(materials, userId);
            return Ok(new ApiResponse("Saved Successfully!"));
        }
        [HasPermission(VEMSAction.Create, VEMSResource.ReferenceMaterialCompletionTracking)]
        [HttpPost("completed")]
        public async Task<IActionResult> MarkAsCompleted()
        {
            var userId = User.FindFirst("id")?.Value;
            await _referenceMaterialService.SaveReferenceMaterialTracking(Domain.Enum.ReferenceMaterialCompletionStatus.Completed, Guid.Parse(userId));
            return Ok(new ApiResponse("Marked as Completed."));
        }
        [HasPermission(VEMSAction.Create, VEMSResource.ReferenceMaterialCompletionTracking)]
        [HttpPost("in-progress")]
        public async Task<IActionResult> MarkAsStarted()
        {
            var userId = User.FindFirst("id")?.Value;
            await _referenceMaterialService.SaveReferenceMaterialTracking(Domain.Enum.ReferenceMaterialCompletionStatus.InProgress, Guid.Parse(userId));
            return Ok(new ApiResponse("Marked as Started."));
        }
        [HasPermission(VEMSAction.View, VEMSResource.ReferenceMaterial)]
        [HttpGet]
        public async Task<IActionResult> GetReferenceMaterial()
        {
            var userId = User.FindFirst("id")?.Value;
            var data = await _referenceMaterialService.GetReferenceMaterial(userId);
            return Ok(new ApiResponse(data));
        }
        [HasPermission(VEMSAction.Create, VEMSResource.ReferenceMaterial)]
        [HttpGet("tracking")]
        public async Task<IActionResult> GetReferenceMaterialTracking([FromQuery] string filterQuery = null, int pageSize = 10, int pageCount = 1)
        {
            var data = await _referenceMaterialService.GetReferenceMaterialTracking(filterQuery, pageSize, pageCount);
            return Ok(new ApiResponse(data));
        }
    }
}
