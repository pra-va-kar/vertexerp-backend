using Amazon.S3.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.Designation;

namespace VertexERP.Service.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }


        public async Task<UnseenNotificationResponse> GetAllUnreadNotifications(string userId, int pageNumber, int pageSize)
        {
            var notifications = (await _notificationRepository
                .FindByCondition(n => n.IsSeen == false && n.UserId == userId))
                .Include(n => n.User);
                
            var filteredData = notifications?.OrderByDescending(x => x.Id)?.Skip((pageNumber - 1) * pageSize)?.Take(pageSize).Select(item => new NotificationResponse
            {
                Id = item.Id,
                UserId = item.UserId,
                FullName = item.User?.FullName, // Handle potential null User
                Message = item.Message,
                NotificationType = item.NotificationType,
                IsActive = item.IsActive,
                Source = item.Source,
                SourceId = item.SourceId,
                IsSeen = item.IsSeen,
                Title = item.Title,
                CreatedOn = item.CreatedOn,
            }).ToList();
            int recordsTotal = notifications?.Count() ?? 0;
            return new UnseenNotificationResponse()
            {
                Notifications = filteredData,
                TotalCount = recordsTotal
            };
        }
        public Task<NotificationDetailResponseDto> GetNotificationsAsync(string userId,int pageSize = 10, int pageCount = 1)
        {
            return _notificationRepository.GetNotificationsAsync(userId,pageSize, pageCount);
        }

        public async Task MarkAllActiveByUserId(string userId)
        {
            var notifications =  await _notificationRepository.FindByCondition(x => x.UserId == userId && x.IsActive == true);
            if (notifications.Any())
            {
                foreach (var item in notifications)
                {
                    item.IsActive = false;
                    await _notificationRepository.Update(item);
                }

            }
            await _notificationRepository.SaveChanges();
        }
        public async Task MarkAsSeen(int notificationId)
        {
            var notification = await (await _notificationRepository.FindByCondition(x => x.Id == notificationId)).FirstOrDefaultAsync();
            if (notification != null)
            {
                notification.IsSeen= true;
                await _notificationRepository.Update(notification);
                await _notificationRepository.SaveChanges();
            }
        }
    }
}
