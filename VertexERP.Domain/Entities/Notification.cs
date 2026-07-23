using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class Notifications : EntityBase
    {
       [ForeignKey("User")]
       public string UserId { get; set; }
       public string Message { get; set; }
       public NotificationType? NotificationType { get; set; }
        public bool? IsActive { get; set; } = true;
       public bool? IsSeen { get; set; } = false;
       [MaxLength(200)]
       public string Title { get; set; }
       [Url] 
       [MaxLength(2083)]
       public string? RedirectionUrl { get; set; }
       public NotificationSource? Source { get; set; }
       [MaxLength(100)]
       public string? SourceId { get; set; }

       public ApplicationUser User { get; set; }
    }
}
