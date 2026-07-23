using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Enum;
using VertexERP.Service.ReviewForm;
using VertexERP.Service.Reviews;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VertexERP.API.ReviewForm
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewFormController : ControllerBase
    {
        private readonly IReviewFormService _reviewFormService;
        private readonly IReviewsService _reviewsService;

        public ReviewFormController(IReviewFormService reviewFormService,
            IReviewsService reviewsService)
        {
            _reviewFormService = reviewFormService;
            _reviewsService = reviewsService;
        }

        [HttpPost("create-edit-form/{formStatus}")]
        [HasPermission(VEMSAction.Create, VEMSResource.ReviewForms)]
        public async Task<IActionResult> FormCreation([FromBody] ReviewFormCreationDTO reviewForm, FormStatus formStatus = FormStatus.Saved)
        {
            if (string.IsNullOrEmpty(reviewForm.Name))
            {
                return BadRequest(new ApiResponse(null, new List<string> {"Name cannot be null or empty."}, HttpStatusCode.BadRequest));
            }
            var loggedInUserId = User.FindFirst("id")?.Value;
            var result = await _reviewFormService.CreateOrEditReviewForm(formStatus, reviewForm, loggedInUserId);
            return Ok(new ApiResponse(result));
        }

        [HttpGet("forms/{formStatus}")]
        [HasPermission(VEMSAction.View, VEMSResource.ReviewForms)]
        public async Task<IActionResult> GetForms(FormStatus formStatus = FormStatus.Saved)
        {
            var result = await _reviewFormService.GetForms(formStatus);
            return Ok(new ApiResponse(result));
        }

        [HttpGet("view-form/{form_label}")]
        public async Task<IActionResult> GetFormDetails(string form_label)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            var questions = await _reviewsService.GetFormDetails(form_label, loggedInUserId);
            return Ok(new ApiResponse(questions));
        }

        [HttpDelete("{formName}")]
        [HasPermission(VEMSAction.Delete, VEMSResource.ReviewForms)]
        public async Task<IActionResult> DeleteForm(string formName)
        {
            var result = await _reviewFormService.Delete(formName);
            return Ok(new ApiResponse(result));
        }
    }
}
