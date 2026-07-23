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
using VertexERP.Service.Reviews;

namespace VertexERP.API.Reviews
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewsService _reviewsService;
        private readonly IMapper _mapper;

        public ReviewsController(IReviewsService reviewsService,
            IMapper mapper)
        {
            _reviewsService = reviewsService;
            _mapper = mapper;
        }


        [HttpGet("view-form/{form_label}")]
        public async Task<IActionResult> GetReviewCriterias(string form_label)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            var questions = await _reviewsService.GetFormDetails(form_label, loggedInUserId);
            return Ok(new ApiResponse(questions));
        }

        [HttpGet("review-id/{reviewId}")]
        public async Task<IActionResult> GetFilledReview(int reviewId)
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                var review = await _reviewsService.GetFilledReviewDetails(reviewId, loggedInUserId);
                return Ok(new ApiResponse(review));
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet("review-history/{employeeId}/{isReviewed}")]
        public async Task<IActionResult> GetReviews(int employeeId, bool isReviewed)
        {
            var reviews = await _reviewsService.GetReviews(employeeId, isReviewed);
            return Ok(new ApiResponse(reviews));
        }

        [HttpGet("team-review-history/{isReviewed}")]
        public async Task<IActionResult> GetTeamReviews(bool isReviewed)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            var reviews = await _reviewsService.GetTeamReviews(isReviewed, loggedInUserId);
            return Ok(new ApiResponse(reviews));
        }

        [HttpPut("initiate/{reviewId}/{formId}")]
        [HasPermission(VEMSAction.Create, VEMSResource.Reviews)]
        public async Task<IActionResult> FormSendToEmployee(int reviewId, int formId, string? RedirectionUrl)
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                var review = await _reviewsService.SendFormToEmployee(reviewId, formId, loggedInUserId, RedirectionUrl);
                return Ok(new ApiResponse(review));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPut("schedule-meeting/{reviewId}/{meetingDate}")]
        [HasPermission(VEMSAction.Update, VEMSResource.Reviews)]
        public async Task<IActionResult> ScheduleMeeting(int reviewId, DateOnly meetingDate, string? redirectionUrl)
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                var review = await _reviewsService.ScheduleMeeting(reviewId, meetingDate, loggedInUserId, redirectionUrl);
                return Ok(new ApiResponse(review));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPost("self-assessment/{reviewId}")]
        public async Task<IActionResult> SelfAssessment(int reviewId, EmployeeReviewCriteriaDTO dto)
        {
            var errors = new List<string>();
            var loggedInUserId = User.FindFirst("id")?.Value;
            var result = await _reviewsService.SelfAssessment(reviewId, dto, FormSaveStatus.Save, loggedInUserId, errors);
            if (errors.Any())
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse(result));
        }

        [HttpPost("self-assessment-draft/{reviewId}")]
        public async Task<IActionResult> SelfAssessmentDraft(int reviewId, EmployeeReviewCriteriaDTO dto)
        {
            var errors = new List<string>();
            var loggedInUserId = User.FindFirst("id")?.Value;
            var result = await _reviewsService.SelfAssessment(reviewId, dto, FormSaveStatus.Draft, loggedInUserId, errors);
            if (errors.Any())
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse(result));
        }

        [HttpPost("supervisor-assessment/{reviewId}")]
        public async Task<IActionResult> SupervisorAssessment(int reviewId, EmployeeReviewCriteriaDTO dto)
        {
            var errors = new List<string>();
            var loggedInUserId = User.FindFirst("id")?.Value;
            var result = await _reviewsService.SupervisorAssessment(reviewId, dto, FormSaveStatus.Save, loggedInUserId, errors);
            if (errors.Any())
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse(result));
        }

        [HttpPost("supervisor-assessment-draft/{reviewId}")]
        public async Task<IActionResult> SupervisorAssessmentDraft(int reviewId, EmployeeReviewCriteriaDTO dto)
        {
            var errors = new List<string>();
            var loggedInUserId = User.FindFirst("id")?.Value;
            var result = await _reviewsService.SupervisorAssessment(reviewId, dto, FormSaveStatus.Draft, loggedInUserId, errors);
            if (errors.Any())
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse(result));
        }

        [HttpPost("review-confirmation/{reviewId}/{nextReviewDate}")]
        [HasPermission(VEMSAction.Update, VEMSResource.Reviews)]
        public async Task<IActionResult> ReviewConfirmation(int reviewId, DateOnly nextReviewDate)
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                var review = await _reviewsService.ReviewConfirmation(reviewId, nextReviewDate, loggedInUserId);
                return Ok(new ApiResponse(review));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet("all")]
        [HasPermission(VEMSAction.View, VEMSResource.Reviews)]
        public async Task<IActionResult> FilterReviews([FromQuery] BaseFilter filter, bool isReviewed)
        {
            var pagedReviews = await _reviewsService.FilterReviews(filter, isReviewed);
            var reviewResponses = _mapper.Map<List<PagedReviewResponse>>(pagedReviews.Items);
            return Ok(new ApiResponse() { Data = new PagedList<PagedReviewResponse>(reviewResponses, pagedReviews.TotalCount, pagedReviews.CurrentPage, pagedReviews.PageSize) });
        }

        [HttpGet("question-types")]
        public IActionResult GetQuestionType()
        {
            var questionTypeDict = EnumExtensions.ToKeyValueList<CriteriaType>();
            return Ok(new ApiResponse() { Data = questionTypeDict });
        }
    }
}