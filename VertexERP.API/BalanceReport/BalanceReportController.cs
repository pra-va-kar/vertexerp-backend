using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Response;
using VertexERP.Service.AssetBalance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VertexERP.API.BalanceReport
{
    [ApiExplorerSettings(GroupName = "Procurement")]

    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin,Manager")]
    public class BalanceReportController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IMapper _mapper;
        private readonly IAssetBalanceService _assetBalanceService;

        public BalanceReportController(Serilog.ILogger logger, 
            IHttpContextProvider httpContextProvider, 
            IMapper mapper,
            IAssetBalanceService assetBalanceService)
        {
            _logger = logger;
            _httpContextProvider = httpContextProvider;
            _mapper = mapper;
            _assetBalanceService = assetBalanceService;
        }

        [HttpGet("{assetId}")]
        public async Task<IActionResult> GetAssetBalance(int assetId)
        {
            var response = await _assetBalanceService.GetBalance(assetId);
            return Ok(new ApiResponse() { Data = response });
        }

        [HttpGet("filter")]
        public async Task<IActionResult> InventoryBalanceReport([FromQuery]BaseFilter filter)
        {
            var response = await _assetBalanceService.Filter(filter);
            return Ok(new ApiResponse() { Data = response });
        }
    }
}
