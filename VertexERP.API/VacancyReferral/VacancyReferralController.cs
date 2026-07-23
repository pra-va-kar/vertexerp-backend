using System.Net;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.Common.Response;
using VertexERP.Service.VacancyReferral;

namespace VertexERP.API.VacancyReferral
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VacancyReferralController : ControllerBase
    {
        private readonly IVacancyReferralService _vacancyReferralService;
        private readonly IMapper _mapper;

        public VacancyReferralController(IVacancyReferralService vacancyReferralService, IMapper mapper)
        {
            _vacancyReferralService = vacancyReferralService;
            _mapper = mapper;
        }
        [HttpGet("{VacancyId}")]
        public async Task<IActionResult> GetById(int VacancyId)
        {
            var loggedInUserId = User.FindFirst("Id").Value;
            List<string> errors = new List<string>();
            var pagedVacancyReferrals = await _vacancyReferralService.GetById(VacancyId, errors, loggedInUserId);
            if (errors.Count > 0)
            {
               return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
            }
            return Ok(new ApiResponse() 
            {   
               Data = pagedVacancyReferrals,
               StatusCode = HttpStatusCode.OK
            });
            
        }
        [HttpGet("view-referral/{referralId}")]
        public async Task<IActionResult> ViewReferral(int referralId)
        {
            List<string> errors = new List<string>();
            await _vacancyReferralService.ViewReferral(referralId, errors);
            if (errors.Count() > 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });

            }
            return Ok(new ApiResponse()
            {
                Data = "Successfully Viewed",
                StatusCode = HttpStatusCode.OK
            });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromForm] VacancyReferralDTO dto)
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                var vacancyReferral = await _vacancyReferralService.CreateOrEdit(dto, loggedInUserId);
                return Ok(new ApiResponse(vacancyReferral));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }
    }
}
