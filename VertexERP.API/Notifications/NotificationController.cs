using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Swashbuckle.AspNetCore.Annotations;
using System.Net;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;
using VertexERP.Service.Designation;
using VertexERP.Service.Notifications;
using VertexERP.Service.RealTimeCommunication;

namespace VertexERP.API.Controllers
{
    [SwaggerTag("HR")]
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public NotificationController( UserManager<ApplicationUser> userManager, INotificationService notificationService, IMapper mapper)
        {
            _userManager = userManager;
            _notificationService = notificationService;
            _mapper = mapper;
        }
        [HttpPut("mark-as-seen")]
        public async Task<IActionResult> MarkAsSeen(int notificationId)
        {
            var userId = User.FindFirst("Id")?.Value;
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Unauthorized(new ApiResponse()
                {
                    StatusCode = HttpStatusCode.Unauthorized,
                });
            }
            await _notificationService.MarkAsSeen(notificationId);
            return Ok(new ApiResponse()
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Data = "Notification Marked as seen."
            });
        }
        [HttpPut("update-isActive-flag")]
        public async Task<IActionResult> MarkIsActiveFlag()
        {
            var userId = User.FindFirst("Id")?.Value;
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Unauthorized(new ApiResponse()
                {
                    StatusCode = HttpStatusCode.Unauthorized,
                });
            }
            await _notificationService.MarkAllActiveByUserId(userId);
            return Ok(new ApiResponse()
            {
                StatusCode = HttpStatusCode.OK,
                Data= "All notifications marked as inactive."
            });
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetClientNotification(int pageNumber = 1, int pageSize = 10, bool unseenOnly = false)
        {
            var userId = User.FindFirst("Id")?.Value;

            if (unseenOnly == false)
            {
                var notifications = await _notificationService.GetNotificationsAsync(userId,pageSize, pageNumber);
                return Ok(new ApiResponse()
                {
                    StatusCode = HttpStatusCode.OK,
                    Data = new Dictionary<string, object>()
                    {
                        { "notifications", notifications.Notifications },
                        { "totalCount", notifications.TotalCount },
                        { "totalActiveCount", notifications.TotalActiveCount},

                    }
                });
            }
            var result = await _notificationService.GetAllUnreadNotifications(userId, pageNumber, pageSize);
            return Ok(new ApiResponse()
            {
                StatusCode = HttpStatusCode.OK,
                Data = new UnseenNotificationResponse()
                {
                    Notifications = result.Notifications,
                    TotalCount = result.TotalCount 
                }
            });
        }

    }
}
