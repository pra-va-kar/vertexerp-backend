using AutoMapper;
using VertexERP.API.AssetRequest;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Service.Asset;
using VertexERP.Service.AssetBalance;
using VertexERP.Service.AssetRequest;
using VertexERP.Service.InventoryAssign;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Net;
using VertexAccounting.Api.Attributes;

namespace VertexERP.API.Inventory_Assign
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin, SuperAdmin, InventoryManager")]
    public class InventoryAssignController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IMapper _mapper;
        private readonly IAssetService _assetService;
        private readonly IAssetRequestService _assetRequestService;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IAssetBalanceService _assetBalanceService;

        public InventoryAssignController(Serilog.ILogger logger,
            IHttpContextProvider httpContextProvider,
            IMapper mapper, IAssetService assetService,
            IAssetRequestService assetRequestService,
            UserManager<ApplicationUser> userManager,
            IAssetBalanceService assetBalanceService)
        {
            _logger = logger;
            _httpContextProvider = httpContextProvider;
            _mapper = mapper;
            _assetService = assetService;
            _assetRequestService = assetRequestService;
            this.userManager = userManager;
            _assetBalanceService = assetBalanceService;
        }

        [HttpPost("assign-to-user")]
        [SuppressModelStateInvalidFilter]
        public async Task<IActionResult> Create([FromBody] InventoryAssignDto request)
        {
            var errors = new List<string>();
            try
            {
                if (!ModelState.IsValid)
                {
                    errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                }
                await Validate(request, errors);
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });

                var savedAssetRequest = await _assetRequestService.InventoryAssign(request);
                return Ok(new ApiResponse() { Data = _mapper.Map<AssetResponseDto>(savedAssetRequest) });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while assigning inventory." } });
            }
        }

        [HttpPost("Return")]
        public async Task<IActionResult> Return(ReturnAssetRequestDto returnRequest)
        {
            try
            {
                await _assetRequestService.ReturnAsset(returnRequest.AssetRequestId, returnRequest.ReturnRemarks);
                return Ok(new ApiResponse() { Data = "Asset Returned successfully." });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while Returning Asset." } });

            }
        }

        private async Task Validate(InventoryAssignDto request, List<string> errors)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(request?.RequestedOn)) _ = DateOnly.Parse(request.RequestedOn);
            }
            catch
            {
                errors.Add("Invalid Request date, Required Format is: mm/dd/yyyy");
            }

            var user = await userManager.FindByIdAsync(request.UserId);
            if (user == null || user?.IsActive == false) errors.Add("Invalid user.");

            var asset = await _assetService.Find(request.AssetId);
            if (asset == null || asset.IsDeleted) errors.Add("Invalid Asset.");

            var availableBalance = await _assetBalanceService.GetBalance(request.AssetId);
            if (request.Quantity > availableBalance.Balance) errors.Add($"Only {availableBalance.Balance} Quantity is available.");
        }
    }
}