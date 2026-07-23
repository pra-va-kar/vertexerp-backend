using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Response;

namespace VertexERP.Service.Notifications
{
    public interface INotificationService
    {
        Task MarkAllActiveByUserId(string userId);
        Task MarkAsSeen(int notificationId);
        Task<NotificationDetailResponseDto> GetNotificationsAsync(
         string userId,
         int pageSize = 10,
         int pageCount = 1
         );
        Task<UnseenNotificationResponse> GetAllUnreadNotifications(string userId, int pageNumber, int pageSize);

    }
}
