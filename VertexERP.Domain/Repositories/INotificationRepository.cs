using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface INotificationRepository : IRepositoryBase<Notifications>
    {
        Task BulkSave(List<Notifications> list);
        Task<NotificationDetailResponseDto> GetNotificationsAsync(
        string userId,
        int pageSize = 10,
        int pageCount = 1);
    }
}
