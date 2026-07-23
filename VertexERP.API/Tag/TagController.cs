using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.Common.Response;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.Tag;

namespace VertexERP.API.Tag
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ITagService _tagService;
        private readonly IMapper _mapper;
        private readonly IAnnouncementTagRepository _announcementTagRepository;

        public TagController(ITagService tagService, IMapper mapper, IAnnouncementTagRepository announcementTagRepository)
        {
            _tagService = tagService;
            _mapper = mapper;
            _announcementTagRepository = announcementTagRepository;
        }
        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var pagedTag = await _tagService.FilterTag(filter);
            var tags = _mapper.Map<List<Domain.Entities.Tag>>(pagedTag.Items);
            return Ok(new ApiResponse() { Data = new PagedList<Domain.Entities.Tag>(tags, pagedTag.TotalCount, pagedTag.CurrentPage, pagedTag.PageSize) });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var tag = await _tagService.GetById(id);
                return Ok(new ApiResponse(tag, null, HttpStatusCode.OK));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPost("create")]
        [Authorize(Roles = "SuperAdmin, CEO, Director, Admin, Manager")]
        public async Task<IActionResult> Create([FromBody] TagDTO tagDTO)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(tagDTO.Title))
            {
                errors.Add("Tag Title is required");
            }
            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }
            var tag = await _tagService.Create(tagDTO);
            return Ok(new ApiResponse(tag));
        }

        [HttpPut("update")]
        [Authorize(Roles = "SuperAdmin, CEO, Director, Admin, Manager")]
        public async Task<IActionResult> Update([FromBody] TagResponse tagResponse)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(tagResponse.Title))
            {
                errors.Add("Department Name is required");
            }
            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }
            try
            {
                var tag = await _tagService.Update(tagResponse);
                return Ok(new ApiResponse(tag, null, HttpStatusCode.OK));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpDelete("delete")]
        [Authorize(Roles = "SuperAdmin, CEO, Director, Admin, Manager")]
        public async Task<IActionResult> Delete(int Id)
        {
            var annoucementTags = (await _announcementTagRepository.FindByCondition(x => x.TagId == Id)).FirstOrDefault();
            if (annoucementTags == null)
            {
                try
                {
                    var tag = await _tagService.Delete(Id);
                    return Ok(new ApiResponse(tag));
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
                }
            }
            return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Tag cannot be deleted."} });
        } 
    }
}
