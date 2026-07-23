using System.ComponentModel.DataAnnotations;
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
using VertexERP.Service.Project;

namespace VertexERP.API.Project
{
    [SwaggerTag("HR")]
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IMapper _mapper;
        
        public ProjectController(IProjectService projectService, IMapper mapper)
        {
            _projectService = projectService;
            _mapper = mapper;
        }
        
        [HttpGet]
        [HasPermission(VEMSAction.View, VEMSResource.Projects)]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter, ProjectStatus? projectStatus = ProjectStatus.Ongoing)
        {
            var project = await _projectService.FilterProject(filter, projectStatus);
            var result = _mapper.Map<List<ProjectServiceDto>>(project.Items);
            return Ok(new ApiResponse() { Data = new PagedList<ProjectServiceDto>(result, project.TotalCount, project.CurrentPage, project.PageSize)});
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([Required][FromRoute] int id)
        {
            var project = await _projectService.GetById(id);
            return Ok(new ApiResponse(project, null, HttpStatusCode.OK));
        }

        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.EmployeeLeaves)]
        public async Task<IActionResult> CreateOrEdit([FromBody] ProjectModel project)
        {
            try
            {
                var projectDto = new ProjectServiceDto
                {
                    Id = project.Id,
                    Name = project.Name,
                    Description = project.Description,
                    Status = project.Status.Value,
                    StartDate = new DateTimeOffset(project.StartDate.ToDateTime(TimeOnly.MinValue)),
                    EndDate = new DateTimeOffset(project.EndDate.ToDateTime(TimeOnly.MinValue)),
                    Remarks = project.Remarks,
                };
                var loggedInUserId = User.FindFirst("id")?.Value;
                var updatedProject = await _projectService.CreateOrEditProject(projectDto, loggedInUserId);
                return Ok(new ApiResponse(updatedProject));
            }
            catch (ValidationException ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }

        }

        [HttpDelete]
        [HasPermission(VEMSAction.Delete, VEMSResource.Projects)]
        public async Task<IActionResult> Delete([Required][FromQuery]int id,[Required][FromQuery] string remarks)
        {
            var loggedInUser = User.FindFirst("id")?.Value;
            await _projectService.DeleteProject(id, remarks, loggedInUser);
            return Ok(new ApiResponse() { Data = "Project Deleted Successfully"});
        }
    }
}
