using System.Net;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;
using VertexERP.Service.AssetCategory;
namespace VertexERP.API.AssetCategory
{
    [SwaggerTag("Inventory")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AssetCategoryController : ControllerBase
    {
        private readonly IAssetCategoryService _assetCategoryService;
        private readonly IMapper _mapper;
        private readonly Serilog.ILogger _logger;
        public AssetCategoryController(IAssetCategoryService assetCategoryService,
            IMapper mapper,
            Serilog.ILogger logger)
        {
            _assetCategoryService = assetCategoryService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        [HasPermission(VEMSAction.View, VEMSResource.Assets)]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var category = await _assetCategoryService.FilterAssetCategory(filter);
            var result = _mapper.Map<List<AssetCategoryResponseDTO>>(category.Items);
            return Ok(new ApiResponse() { Data = new PagedList<AssetCategoryResponseDTO>(result, category.TotalCount, category.CurrentPage, category.PageSize) });
        }
        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.Assets)]
        public async Task<IActionResult> AddOrEdit([FromBody] AssetCategoryDTO request)
        {
            var errors = new List<string>();
            try
            {
                await Validate(request, errors);
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                var assetCategory = await _assetCategoryService.AddEditAssetCategory(request);
                return Ok(new ApiResponse(assetCategory));
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while saving asset category." } });
            }
        }
        //[HttpDelete("{assetCategoryId}")]
        //public async Task<IActionResult> Delete([Required] int assetCategoryId)
        //{
        //    await _assetCategoryService.DeleteAssetCategory(assetCategoryId);
        //    return Ok(new ApiResponse() { Data = "Category Deleted Successfully." });
        //}

        [HttpGet("asset-categories")]
        [Authorize]
        [HasPermission(VEMSAction.View, VEMSResource.Assets)]
        public async Task<IActionResult> GetAssetCategoriesList(AssetType assetType)
        {
            var assetCategories = await _assetCategoryService.GetAssetCategoriesList(assetType);
            return Ok(new ApiResponse() { Data = assetCategories });
        }

        [HttpGet("assets-under-categories")]
        [Authorize]
        [HasPermission(VEMSAction.View, VEMSResource.Assets)]
        public async Task<IActionResult> GetAssetsUnderCategories()
        {
            var assetCategories = await _assetCategoryService.GetAssetsUnderCategories();
            return Ok(new ApiResponse() { Data = assetCategories });
        }
        private async Task Validate(AssetCategoryDTO request, List<string> errors)
        {
            if (!await _assetCategoryService.IsNameUnique(request.Name, request.Type))
            {
                errors.Add("Asset Category Name must be unique.");
            }
        }
    }
}