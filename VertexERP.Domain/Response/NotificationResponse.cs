using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Response
{
    public class NotificationResponse
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Message { get; set; }
        public NotificationType? NotificationType { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsSeen { get; set; }
        public string Title { get; set; }
        public string? RedirectionUrl { get; set; }
        public NotificationSource? Source { get; set; }
        public string? SourceId { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
    }
    public class UnseenNotificationResponse
    {
        public List<NotificationResponse>? Notifications { get; set; }
        public int? TotalCount { get; set; }
    }

}
