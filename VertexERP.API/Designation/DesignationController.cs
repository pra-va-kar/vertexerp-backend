using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Response;
using VertexERP.Service.Designation;

namespace VertexERP.API.Designation
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DesignationController : ControllerBase
    {
        private readonly IDesignationService _designationService;
        private readonly IMapper _mapper;

        public DesignationController(IDesignationService designationService, IMapper mapper)
        {
            _designationService = designationService;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var pagedDesignation = await _designationService.FilterDesignation(filter);
            var designations = _mapper.Map<List<DesignationResponse>>(pagedDesignation.Items);
            return Ok(new ApiResponse() { Data = new PagedList<DesignationResponse>(designations, pagedDesignation.TotalCount, pagedDesignation.CurrentPage, pagedDesignation.PageSize) });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var designation = await _designationService.GetById(id);
                return Ok(new ApiResponse(designation, null, HttpStatusCode.OK));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.Designations)]
        public async Task<IActionResult> Create([FromBody] DesignationDTO designationDTO)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(designationDTO.Designation))
            {
                errors.Add("Designation Name is required.");
            }
            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }
            var loggedInUserId = User.FindFirst("id")?.Value;
            var designation = await _designationService.Create(designationDTO, loggedInUserId);
            return Ok(new ApiResponse(designation));
        }

        [HttpPut]
        [HasPermission(VEMSAction.Update, VEMSResource.Designations)]
        public async Task<IActionResult> Update([FromBody] DesignationResponse designationResponse )
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(designationResponse.Designation))
            {
                errors.Add("Designation Name is required.");
            }
            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }
            var loggedInUserId = User.FindFirst("id")?.Value;
            try
            {
                var designation = await _designationService.Update(designationResponse, loggedInUserId);
                return Ok(new ApiResponse(designation, null, HttpStatusCode.OK));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpDelete]
        [HasPermission(VEMSAction.Delete, VEMSResource.Designations)]
        public async Task<IActionResult> Delete(int Id)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            try
            {
                var designation = await _designationService.Delete(Id, loggedInUserId);
                return Ok(new ApiResponse(designation));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }
    }
}
