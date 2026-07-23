using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Service.Policy;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VertexERP.API.Policy
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PolicyController : ControllerBase
    {
        private readonly IPolicyService _policyService;

        public PolicyController(IPolicyService policyService)
        {
            _policyService = policyService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _policyService.GetAll();
            return Ok(new ApiResponse(result));
        }

        [HttpGet("archived-policy")]
        [HasPermission(VEMSAction.View, VEMSResource.Policy)]
        public async Task<IActionResult> GetArchivedPolicy()
        {
            var result = await _policyService.GetArchivedPolicy();
            return Ok(new ApiResponse(result));
        }

        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.Policy)]
        public async Task<IActionResult> CreateOrEdit([FromForm] List<PolicyDTO> dto) 
        {
            if (dto.Count < 1)
            {
                return BadRequest(new ApiResponse(null, new List<string> { "Invalid or empty policy data provided." }, HttpStatusCode.BadRequest));
            }
            var loggedInUserId = User.FindFirst("Id")?.Value;
            var result = await _policyService.CreateOrEdit(dto, loggedInUserId);
            return Ok(new ApiResponse(result));
        }

        [HttpDelete]
        [HasPermission(VEMSAction.Delete, VEMSResource.Policy)]
        public async Task<IActionResult> Delete([FromQuery] string policyName)
        {
            var loggedInUserId = User.FindFirst("Id")?.Value;
            var result = await _policyService.Delete(policyName, loggedInUserId);
            return Ok(new ApiResponse(result));
        }
    }
}
