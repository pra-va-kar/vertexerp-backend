using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.Common.Response;
using VertexERP.Service.ExitFeedbackForm;

namespace VertexERP.API.ExitFeedbackForm
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ExitFeedbackFormController(IExitFeedbackFormService _exitFormService) : ControllerBase
    {
        [HttpPost("create-form")]
        public async Task<IActionResult> CreateExitForm(List<CreateExitFormDTO> dto)
        {
            var loggedInUserId = User.FindFirst("Id")?.Value;
            var result = await _exitFormService.CreateOrEditExitForm(dto, loggedInUserId);
            return Ok(new ApiResponse(result));
        }

        [HttpGet("form-details")]
        public async Task<IActionResult> GetExitFormDetails()
        {
            var loggedInUserId = User.FindFirst("Id")?.Value;
            var result = await _exitFormService.GetExitFormDetails(loggedInUserId);
            return Ok(new ApiResponse(result));
        }

        [HttpPost("fill-form")]
        public async Task<IActionResult> FillExitFeedbackForm([FromBody] List<FillExitFormDTO> dto)
        {
            try
            {
                var loggedInUserId = User.FindFirst("Id")?.Value;
                var result = await _exitFormService.FillFeedbackForm(dto, loggedInUserId);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } }); ;
            }
        }

        [HttpGet("filled-form-detail-byId/{employeeId}")]
        public async Task<IActionResult> FilledFormDetails(int employeeId)
        {
            var loggedInUserId = User.FindFirst("Id")?.Value;
            var result = await _exitFormService.GetFilledExitFormDetail(employeeId, loggedInUserId);
            return Ok(new ApiResponse(result));
        }
    }
}
