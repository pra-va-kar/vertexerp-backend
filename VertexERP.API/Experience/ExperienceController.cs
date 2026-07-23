using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.Common.Response;
using VertexERP.Service.Experience;

namespace VertexERP.API.Experience
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExperienceController : ControllerBase
    {
        private readonly IExperienceService _experienceService;
        private readonly IMapper _mapper;

        public ExperienceController(IExperienceService experienceService, IMapper mapper)
        {
            _experienceService = experienceService;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var experiences = await _experienceService.GetAll();
            var data = _mapper.Map<List<ExperienceDTO>>(experiences);
            return Ok(new ApiResponse(data)); 
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var experience = await _experienceService.GetById(id);
                return Ok(new ApiResponse(experience, null, HttpStatusCode.OK));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin, CEO, Director, Admin, Manager, HR")]
        public async Task<IActionResult> CreateOrEdit([FromBody] ExperienceDTO experienceDTO)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(experienceDTO.Name))
            {
                errors.Add("Name is required.");
            }
            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }
            var loggedInUserId = User.FindFirst("id")?.Value;
            var experience = await _experienceService.CreateOrEdit(experienceDTO, loggedInUserId);
            return Ok(new ApiResponse(experience));
        }

        [HttpDelete]
        [Authorize(Roles = "SuperAdmin, CEO, Director, Admin, Manager, HR")]
        public async Task<IActionResult> Delete(int Id)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            try
            {
                var experience = await _experienceService.Delete(Id);
                return Ok(new ApiResponse(experience));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }
    }
}
