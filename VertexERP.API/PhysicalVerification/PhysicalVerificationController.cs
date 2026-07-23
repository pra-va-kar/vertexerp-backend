using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;
using VertexERP.Service.Asset;
using VertexERP.Service.PhysicalVerfication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;
using VertexAccounting.Api.Attributes;

namespace VertexERP.API.PhysicalVerification
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin, Admin")]
    public class PhysicalVerificationController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IPhysicalVerificationService _physicalVerificationService;

        public PhysicalVerificationController(Serilog.ILogger logger,
            IHttpContextProvider httpContextProvider,
            IMapper mapper,
            UserManager<ApplicationUser> userManager,
            IPhysicalVerificationService physicalVerificationService)
        {
            _logger = logger;
            _httpContextProvider = httpContextProvider;
            _mapper = mapper;
            this.userManager = userManager;
            _physicalVerificationService = physicalVerificationService;
        }

        [HttpPost("verify")]
        [SuppressModelStateInvalidFilter]
        public async Task<IActionResult> Create([FromBody] PhysicalVerificationRequestDto request)
        {
            var errors = new List<string>();
            try
            {
                if (!ModelState.IsValid)
                {
                    errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                }
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });

                var savedAssetRequest = await _physicalVerificationService.Verify(request);
                return Ok(new ApiResponse() { Data = _mapper.Map<PhysicalVerificationResponse>(savedAssetRequest) });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while physical verifying the assets." } });
            }
        }

        [HttpGet("verification-log")]
        public async Task<IActionResult> FilterVerifications([FromQuery] BaseFilter filter, [FromQuery] int assetRequestId)
        {
            var pagedLogs = await _physicalVerificationService.FilterVerifications(filter, assetRequestId);
            var logs = _mapper.Map<List<PhysicalVerificationResponse>>(pagedLogs.Items);
            return Ok(new ApiResponse() { Data = new PagedList<PhysicalVerificationResponse>(logs, pagedLogs.TotalCount, pagedLogs.CurrentPage, pagedLogs.PageSize) });
        }
    }
}
