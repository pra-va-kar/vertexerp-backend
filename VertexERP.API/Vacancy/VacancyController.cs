using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Response;
using VertexERP.Service.Vacancy;

namespace VertexERP.API.Vacancy
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VacancyController : ControllerBase
    {
        private readonly IVacancyService _vacancyService;
        private readonly IMapper _mapper;

        public VacancyController(IVacancyService vacancyService, IMapper mapper)
        {
            _vacancyService = vacancyService;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            var pagedVacancies = await _vacancyService.FilterVacancy(filter, loggedInUserId);
            var vacancies = _mapper.Map<List<VacancyResponse>>(pagedVacancies.Items);
            return Ok(new ApiResponse() { Data = new PagedList<VacancyResponse>(vacancies, pagedVacancies.TotalCount, pagedVacancies.CurrentPage, pagedVacancies.PageSize) });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var department = await _vacancyService.GetById(id);
                return Ok(new ApiResponse(department, null, HttpStatusCode.OK));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.Vacancy)]
        public async Task<IActionResult> Create([FromForm] VacancyDTO dto)
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                var vacancy = await _vacancyService.CreateOrEdit(dto, loggedInUserId);
                return Ok(new ApiResponse(vacancy));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpDelete]
        [HasPermission(VEMSAction.Delete, VEMSResource.Vacancy)]
        public async Task<IActionResult> Delete(int Id)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            try
            {
                var vacancy = await _vacancyService.Delete(Id, loggedInUserId);
                return Ok(new ApiResponse(vacancy));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }
    }
}
