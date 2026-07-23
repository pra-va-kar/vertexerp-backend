using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Response
{
    public class NotificationDetailResponseDto
    {
        public List<NotificationResponse> Notifications { get; set; }
        public int TotalCount { get; set; }
        public int TotalActiveCount { get; set; }   
    }
}
