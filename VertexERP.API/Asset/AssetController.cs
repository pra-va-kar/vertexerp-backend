using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.Asset;
using VertexERP.Service.AssetBalance;
using VertexERP.Service.PurchaseRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using SelectPdf;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using VertexAccounting.Api.Attributes;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;

namespace VertexERP.API.Asset
{
    [SwaggerTag("Inventory")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AssetController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IMapper _mapper;
        private readonly IAssetService _assetService;
        TimeZoneInfo nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
        private readonly IAssetBalanceService _assetBalanceService;
        private readonly IHostEnvironment _hostingEnvironment;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAssetRepository _assetRepository;
        private readonly ICountryRepository _countryRepository;

        public AssetController(Serilog.ILogger logger,
            IHttpContextProvider httpContextProvider,
            IMapper mapper,
            IAssetService assetService,
            IAssetBalanceService assetBalanceService,
            IHostEnvironment hostingEnvironment,UserManager<ApplicationUser> userManager, IAssetRepository assetRepository, ICountryRepository countryRepository)
        {
            _logger = logger;
            _httpContextProvider = httpContextProvider;
            _mapper = mapper;
            _assetService = assetService;
            _assetBalanceService = assetBalanceService;
            _hostingEnvironment = hostingEnvironment;
            _userManager = userManager;
            _assetRepository = assetRepository;
            _countryRepository = countryRepository;
        }

        [HttpGet("all")]
        [HasPermission(VEMSAction.View, VEMSResource.Assets)]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var pagedAssets = await _assetService.FilterAssets(filter);
            var assets = _mapper.Map<List<AssetDetailDto>>(pagedAssets.Items);
            foreach (var asset in assets)
            {
                var balance = await _assetBalanceService.GetBalance(asset.Id);
                asset.Balance = balance.Balance;
                asset.UnitTypeName = asset.UnitType.ToString();
                asset.TypeName = EnumExtensions.GetEnumDisplayName(asset.Type);

            }
            return Ok(new ApiResponse() { Data = new PagedList<AssetDetailDto>(assets, pagedAssets.TotalCount, pagedAssets.CurrentPage, pagedAssets.PageSize) });
        }


        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.Assets)]

        public async Task<IActionResult> AddOrEdit([FromBody] AssetRequestCreateDto request)
        {
            var errors = new List<string>();
            try
            {
                if (!ModelState.IsValid)
                {
                    errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                }
                await ValidateAssetCreation(request, errors);
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                var savedAsset = await _assetService.AddEditAsset(request);
                return Ok(new ApiResponse()
                {
                    StatusCode = HttpStatusCode.Created,
                    Data = "Successfully saved/updated the inventory asset."
                });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while saving inventory." } });

            }
        }
        [HttpGet("unit-types")]
        [HasPermission(VEMSAction.View, VEMSResource.Assets)]
        public IActionResult GetUnitTypes()
        {
            var unitTypeList = EnumExtensions.ToKeyValueList<UnitType>();
            return Ok(new ApiResponse { Data = unitTypeList });
        }
        [HttpGet("asset-types")]
        [HasPermission(VEMSAction.View, VEMSResource.Assets)]
        public IActionResult GetAssetTypeList()
        {
            var assetTypeDict = EnumExtensions.ToKeyValueList<AssetType>();
            return Ok(new ApiResponse() { Data = assetTypeDict });
        }
        [HttpDelete]
        [HasPermission(VEMSAction.Delete, VEMSResource.Assets)]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            try
            {
                await _assetService.DeleteAsset(id);
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Error while deleting inventory.", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while deleting inventory." } });
            }
            return Ok(new ApiResponse() { Data = "Inventory Deleted Successfully." });
        }


        [HttpGet("{id}")]
        [HasPermission(VEMSAction.Create, VEMSResource.Assets)]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _assetService.Find(id);
            var asset = _mapper.Map<AssetDetailDto>(response);
            var balance = await _assetBalanceService.GetBalance(asset.Id);
            asset.Balance = balance.Balance;
            asset.UnitTypeName = asset.UnitType.ToString();
            asset.TypeName = asset.Type.ToString();

            return Ok(new ApiResponse() { Data = asset });
        }
        [HttpPost("asset-count")]
        [HasPermission(VEMSAction.Create, VEMSResource.Assets)]
        public async Task<IActionResult> TotalAssetCount()
        {
            int count = await _assetService.GetAllAssetCount();
            return Ok(new ApiResponse(count));
        }

        [HttpPost("asset-asign")]
        [HasPermission(VEMSAction.Create, VEMSResource.Assets)]
        public async Task<IActionResult> AssignAsset(AssetAssignDTO dto)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            var result = await _assetService.AssignAssets(dto, loggedInUserId);
            return Ok(new ApiResponse(result));
        }

        private async Task Validate(AssetDto request, List<string> errors)
        {
            if (!await _assetService.IsNameUnique(request.Name, request.Id > 0 ? request.Id : null))
            {
                errors.Add("Inventory Name must be unique");
            }
        }
        private async Task ValidateAssetCreation(AssetRequestCreateDto request, List<string> errors)
        {
            if (!await _assetService.IsNameUnique(request.Name, request.Id > 0 ? request.Id : null))
            {
                errors.Add("Inventory Name must be unique");
            }
        }

    }
}