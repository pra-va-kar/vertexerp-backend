using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Response;
using VertexERP.Service.Department;

namespace VertexERP.API.DepartmentController
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        private readonly IMapper _mapper;

        public DepartmentController(IDepartmentService departmentService, IMapper mapper)
        {
            _departmentService = departmentService;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var pagedDepartment = await _departmentService.FilterDepartment(filter);
            var departments = _mapper.Map<List<DepartmentResponse>>(pagedDepartment.Items);
            return Ok(new ApiResponse() { Data = new PagedList<DepartmentResponse>(departments, pagedDepartment.TotalCount, pagedDepartment.CurrentPage, pagedDepartment.PageSize) });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var department = await _departmentService.GetById(id);
                return Ok(new ApiResponse(department, null, HttpStatusCode.OK));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.Departments)]
        public async Task<IActionResult> Create([FromBody] DepartmentDTO departmentDTO)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(departmentDTO.DepartmentName))
            {
                errors.Add("Department Name is required.");
            }
            if (string.IsNullOrWhiteSpace(departmentDTO.Alias))
            {
                errors.Add("Alias is required.");
            }
            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }
            var loggedInUserId = User.FindFirst("id")?.Value;
            var department = await _departmentService.Create(departmentDTO, loggedInUserId);
            return Ok(new ApiResponse(department));
        }

        [HttpPut]
        [HasPermission(VEMSAction.Update, VEMSResource.Departments)]
        public async Task<IActionResult> Update([FromBody] DepartmentResponse departmentResponse)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(departmentResponse.DepartmentName))
            {
                errors.Add("Department Name is required.");
            }
            if (string.IsNullOrWhiteSpace(departmentResponse.Alias))
            {
                errors.Add("Alias is required.");
            }
            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }
            var loggedInUserId = User.FindFirst("id")?.Value;
            try
            {
                var department = await _departmentService.Update(departmentResponse, loggedInUserId);
                return Ok(new ApiResponse(department, null, HttpStatusCode.OK));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpDelete]
        [HasPermission(VEMSAction.Delete, VEMSResource.Departments)]
        public async Task<IActionResult> Delete(int Id)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            try
            {
                var department = await _departmentService.Delete(Id, loggedInUserId);
                return Ok(new ApiResponse(department));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }
    }
}
