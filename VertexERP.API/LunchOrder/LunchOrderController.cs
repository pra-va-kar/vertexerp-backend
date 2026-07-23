using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations;
using System.Net;
using VertexERP.API.Accounts;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Service.LunchOrdersService;

namespace VertexERP.API.LunchOrder
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    public class LunchOrderController : Controller
    {
        private readonly ILunchOrderService _lunchOrderService;
        private readonly UserManager<ApplicationUser> _userManager;

        public LunchOrderController(ILunchOrderService lunchOrderService, UserManager<ApplicationUser> userManager)
        {
            _lunchOrderService = lunchOrderService;
            _userManager = userManager;
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddLunchOrder(LunchOrderRequestDto request)
        {
            List<string> errors = new List<string>();
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                request.UserId = loggedInUserId;    
                var user = await _userManager.FindByIdAsync(loggedInUserId);
                if (user == null)
                {
                    return BadRequest(new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "User not found" } });
                }
                _lunchOrderService.ValidateLunchOrderRequest(request,errors);
                if (errors.Count > 0)
                {
                    return BadRequest(new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = errors });

                }
                await _lunchOrderService.SaveLunchOrder(request, errors);
                return Ok(new ApiResponse() {Data= "Successfully added lunch order", StatusCode = HttpStatusCode.OK });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPost("single-day-lunch-order")]
        public async Task<IActionResult> AddSingleDayLunchOrder(SingleDayLunchOrderDTO request)
        {
            List<string> errors = new List<string>();
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                request.UserId = loggedInUserId;
                var user = await _userManager.FindByIdAsync(loggedInUserId);
                if (user == null)
                {
                    return BadRequest(new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "User not found" } });
                }
                _lunchOrderService.ValidateSingleDayLunchOrderRequest(request, errors);
                if (errors.Count > 0)
                {
                    return BadRequest(new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                }
                var response = await _lunchOrderService.SaveLunchForSingleDay(request, errors);
                if (errors.Count > 0)
                {
                    return BadRequest(new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = errors });

                }
                return Ok(new ApiResponse(response));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetEmployeesDinnerDetails([FromQuery] QueryParamsRequestDto dto, [FromQuery, Required] DateOnly fromDate, [FromQuery,Required] DateOnly toDate, [FromQuery] LunchOrderType? orderType = null)
        {
            try
            {
                var response = await _lunchOrderService.GetEmployeesDinnerDetails(fromDate, toDate,dto.FilterQuery,  dto.PageSize ?? 10, dto.PageCount ?? 1,orderType);
                return Ok(new ApiResponse()
                {
                    
                    Data = new Dictionary<string, object>()
                    {
                        { "count", response.TotalCount},
                        { "employees", response.Employees }
                    },
                    StatusCode = HttpStatusCode.OK
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpGet("week")]
        public async Task<IActionResult> GetDinnerSheet()
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            if(loggedInUserId == null)
            {
                return BadRequest(new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "User not found" } });
            }
            var response = await _lunchOrderService.GetDinnerSheetForWeekAsync(loggedInUserId);
            return Ok(new ApiResponse()
            {
                Data = response,
                StatusCode = HttpStatusCode.OK
            });
        }
        [Authorize]
        [HttpGet("summary")]
        public async Task<IActionResult> GetLunchOrderSummary([FromQuery] DateOnly? date)
        {
            date ??= DateOnly.FromDateTime(DateTime.Now);
            var response = await _lunchOrderService.GetLunchOrderSummaryAsync(date);
            return Ok(new ApiResponse()
            {
                Data = response,
                StatusCode = HttpStatusCode.OK
            });
        }

        [HttpGet("lunch-order-type")]
        public IActionResult GetLunchOrderType()
        {
            var lunchOrderTypeDict = EnumExtensions.ToKeyValueList<LunchOrderType>();
            return Ok(new ApiResponse() { Data = lunchOrderTypeDict });
        }
    }
}
