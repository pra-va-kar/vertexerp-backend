using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VertexERP.Common.Response;
using VertexERP.Service.OrganizationChart;

namespace VertexERP.API.OrganizationChart
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationChartController : ControllerBase
    {
        private readonly IOrganizationChartService _organizationChartService;

        public OrganizationChartController(IOrganizationChartService organizationChartService)
        {
            _organizationChartService = organizationChartService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var result = await _organizationChartService.Get();
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

    }
}
