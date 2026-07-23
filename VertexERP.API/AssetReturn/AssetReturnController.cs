using Amazon.S3.Model.Internal.MarshallTransformations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.Common.Response;
using VertexERP.Domain.Repositories;
using VertexERP.Service.AssetRequest;
using VertexERP.Service.AssetReturn;
using System.Net;
using VertexERP.API.Extension;
using Microsoft.AspNetCore.Identity;
using VertexERP.Domain.Entities;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
namespace VertexERP.API.AssetReturn
{
    [SwaggerTag("Inventory")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AssetReturnController : Controller
    {
        private readonly IAssetReturnService _assetReturnService;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly UserManager<ApplicationUser> _userManager;
        public AssetReturnController(IAssetReturnService assetReturnService,IHttpContextProvider httpContextProvider, UserManager<ApplicationUser> userManager)
        {
            _assetReturnService = assetReturnService;
            _httpContextProvider = httpContextProvider;
            _userManager = userManager;
        }

        [HttpGet("{assetRequestId}")]
        [HasPermission(VEMSAction.View, VEMSResource.AssetReturn)]
        public async Task<IActionResult> RequestAssetReturnDetail(int assetRequestId)
        {
            var errors = new List<string>();
            var result = await _assetReturnService.RequestAssetReturnDetail(assetRequestId, errors);
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse()
                {
                    Errors = errors,
                    StatusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new ApiResponse()
            {
                Data = result,
                StatusCode = HttpStatusCode.OK
            });
        }

        [HttpPost("update-status")]
        [HasPermission(VEMSAction.Create, VEMSResource.AssetReturn)]
        public async Task<IActionResult> ApproveAssetReturn(AssetReturnApproveDto dto)
        {
            var errors = new List<string>();
            await _assetReturnService.ApproveAssetReturn(dto, errors);
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse()
                {
                    Errors = errors,
                    StatusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new ApiResponse()
            {
                Data = "Successfully approved/rejected",
                StatusCode = HttpStatusCode.OK
            });
        }

        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.AssetReturn)]
        public async Task<IActionResult> RequestAssetReturn(AssetReturnRequestDto dto)
        {
            var errors = new List<string>();
            await _assetReturnService.RequestAssetReturn(dto, errors);
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse()
                {
                    Errors = errors,
                    StatusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new ApiResponse()
            {
                Data = "Successfully requested",
                StatusCode = HttpStatusCode.OK
            });
        }

        [HttpGet("pending-requests")]
        [HasPermission(VEMSAction.View, VEMSResource.AssetReturn)]
        public async Task<IActionResult> GetPendingAssetReturnRequests(int? pageNumber = 1, int? pageSize = 10)
        {
            var errors = new List<string>();
            var loggedInUserId = _httpContextProvider.GetCurrentUserId();
            var role = await _userManager.GetRolesAsync(await _userManager.FindByIdAsync(loggedInUserId));
            if(role.FirstOrDefault() == "HR")
            {
                var allPendingResults = await _assetReturnService.GetPendingAssetReturnRequests(null,pageNumber, pageSize);
                if (errors.Count > 0)
                {
                    return BadRequest(new ApiResponse()
                    {
                        Errors = errors,
                        StatusCode = HttpStatusCode.BadRequest
                    });
                }
                return Ok(new ApiResponse()
                {
                    Data = allPendingResults,
                    StatusCode = HttpStatusCode.OK
                });

            }
            var loggedInUserRequests = await _assetReturnService.GetPendingAssetReturnRequests(loggedInUserId,pageNumber, pageSize);
            return Ok(new ApiResponse()
            {
                Data = loggedInUserRequests,
                StatusCode = HttpStatusCode.OK
            });
        }
    }
}
