using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Service.FiscalYear;

namespace VertexERP.API.FiscalYear
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FiscalYearController : ControllerBase
    {
        private readonly IFiscalYearService _fiscalYearService;

        public FiscalYearController(IFiscalYearService fiscalYearService)
        {
            _fiscalYearService = fiscalYearService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _fiscalYearService.GetAll();
            return Ok( new ApiResponse(result));
        }

        [HttpPut]
        [HasPermission(VEMSAction.Update, VEMSResource.FiscalYear)]
        public async Task<IActionResult> Edit([FromBody] EditfiscalYearDTO fiscalYearDTO)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(fiscalYearDTO.Name))
            {
                errors.Add("Name is Required.");
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            var loggedInUser = User.FindFirst("id")?.Value;
            var result = await _fiscalYearService.Edit(fiscalYearDTO, loggedInUser, errors);
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse(result));
        }
    }
}
