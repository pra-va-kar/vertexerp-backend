using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Response;
using VertexERP.Service.Announcement;
using VertexERP.Service.AwsService;

namespace VertexERP.API.Announcement
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AnnouncementController : ControllerBase
    {
        private readonly IAnnouncementService _announcementService;
        private readonly IMapper _mapper;
        private readonly IAwsService _awsService;

        public AnnouncementController(IAnnouncementService announcementService, IMapper mapper, IAwsService awsService)
        {
            _announcementService = announcementService;
            _mapper = mapper;
            _awsService = awsService;
        }

        [HasPermission(VEMSAction.View, VEMSResource.Annoucements)]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var pagedAnnouncement = await _announcementService.FilterAnnouncement(filter);
            var announcements = _mapper.Map<List<AnnouncementResponse>>(pagedAnnouncement.Items);
            return Ok(new ApiResponse() { Data = new PagedList<AnnouncementResponse>(announcements, pagedAnnouncement.TotalCount, pagedAnnouncement.CurrentPage, pagedAnnouncement.PageSize) });
        }

        [HasPermission(VEMSAction.View, VEMSResource.Annoucements)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var announcement = await _announcementService.GetById(id);
                return Ok(new ApiResponse(announcement, null, HttpStatusCode.OK));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpPost]
        [HasPermission(VEMSAction.Create, VEMSResource.Annoucements)]
        public async Task<IActionResult> Create([FromForm] AddEditAnnouncementDTO addEdit)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(addEdit.Title))
            {
                errors.Add("Announcement Title is required");
            }
            if (string.IsNullOrWhiteSpace(addEdit.Description))
            {
                errors.Add("Description is required");
            }
            if(addEdit.FromDate == null)
            {
                errors.Add("From Date is Required.");
            }
            if (addEdit.ToDate == null)
            {
                errors.Add("To Date is Required.");
            }
            if (addEdit.FromDate.HasValue && DateOnly.FromDateTime(addEdit.FromDate.Value.DateTime) < DateOnly.FromDateTime(DateTimeOffset.Now.DateTime))
            {
                errors.Add("From Date should be today or a future date.");
            }
            if (addEdit.ToDate < addEdit.FromDate)
            {
                errors.Add("To Date should be later than From Date.");
            }
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            var loggedInUserId = User.FindFirst("id")?.Value;
            var announcement = await _announcementService.CreateOrEdit(addEdit, loggedInUserId);
            return Ok(new ApiResponse(announcement));
        }

        [HttpDelete]
        [HasPermission(VEMSAction.Delete, VEMSResource.Annoucements)]
        public async Task<IActionResult> Delete(int Id)
        {
            try
            {
                var announcement = await _announcementService.Delete(Id);
                return Ok(new ApiResponse(announcement));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpGet("active")]
        [HasPermission(VEMSAction.View, VEMSResource.Annoucements)]
        public async Task<IActionResult> getActiveAnnouncement([FromQuery] DateOnly? fromDate)
        {
            try
            {
                var announcement = await _announcementService.GetActiveAnnouncements(fromDate);
                return Ok(new ApiResponse(announcement));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        
    }
}