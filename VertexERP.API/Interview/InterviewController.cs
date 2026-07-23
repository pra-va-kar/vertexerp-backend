using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Service.Interview;

namespace VertexERP.API.Interview
{

    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InterviewController : ControllerBase
    {
        private readonly IInterviewService _interviewService;

        public InterviewController(IInterviewService interviewService)
        {
            _interviewService = interviewService;
        }

        [HttpPost("Assign-Interviewer")]
        [HasPermission(VEMSAction.Create, VEMSResource.Interview)]

        public async Task<IActionResult> AssignInterviewer([Required] int VacancyId, [Required] int InterviewerId)
        {
            try
            {
                var result = await _interviewService.AssignInterviewer(VacancyId, InterviewerId);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPost("Interview-Evaluation")]
        
        public async Task<IActionResult> InterviewEvaluation(InterviewDTO interviewDTO)
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                var result = await _interviewService.CreateOrEdit(interviewDTO, loggedInUserId);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet("Interview-Evaluation-Details")]

        public async Task<IActionResult> GetInterviewEvaluationDetail ([Required] int Id)
        {
            try
            {
                var result = await _interviewService.GetInterviewEvaluationDetails(Id);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet("Criteria-Category")]

        public async Task<IActionResult> GetCriteriaCategory()
        {
            var result = await _interviewService.GetInterviewCrtieria();
            return Ok(new ApiResponse(result));
        }

        [HttpGet("Interviewed-Applicants")]

        public async Task<IActionResult> GetInterviewedApplicants([Required] int VacancyId)
        {
            var result = await _interviewService.GetInterviewedApplicants(VacancyId);
            return Ok(new ApiResponse(result));
        }
    }
}
