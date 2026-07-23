using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.Common.Response;
using VertexERP.Domain.Response;
using VertexERP.Service.Resignation;

namespace VertexERP.API.Resignation
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ResignationController(IResignationService _resignationService) : ControllerBase
    {
        [HttpPost("initiate-resignation")]
        public async Task<IActionResult> InitiateResignation(AddResignationDTO dto)
        {
            var loggedInUserId = User.FindFirst("Id")?.Value;
            var result = await _resignationService.InitiateResignation(dto, loggedInUserId);
            return Ok(new ApiResponse(result));
        }

        [HttpGet("my-approvals")]
        public async Task<IActionResult> MyApprovals([FromQuery] BaseFilter filter, bool isOngoing)
        {
            var loggedInUserId = User.FindFirst("Id")?.Value;
            var result = await _resignationService.MyApprovals(filter, isOngoing, loggedInUserId);
            var approvals = result.Items;
            return Ok(new ApiResponse(){
                Data = new PagedList<ViewResignationDetailDTO>(approvals, result.TotalCount, result.CurrentPage, result.PageSize)
            });
        }

        [HttpPut("approval")]
        public async Task<IActionResult> RequestApproval(ResignationApprovalDTO dto)
        {
            try
            {
                var loggedInUserId = User.FindFirst("Id")?.Value;
                var result = await _resignationService.ResignationRequestApproval(dto, loggedInUserId);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }
    }
}
