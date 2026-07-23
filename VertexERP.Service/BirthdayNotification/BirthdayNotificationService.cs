using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Service.RealTimeCommunication;

namespace VertexERP.Service.BirthdayNotification
{
    public class BirthdayNotificationService : IBirthdayNotificationService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        DateOnly currentDateInNepal = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time")).Date);
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly INotificationRepository _notificationRepository;
        public BirthdayNotificationService(IEmployeeRepository employeeRepository,
            UserManager<ApplicationUser> userManager,
            IHubContext<RealTimeCommunicationHub> hubContext,
            INotificationRepository notificationRepository)
        {
            _employeeRepository = employeeRepository;
            _userManager = userManager;
            _hubContext = hubContext;
            _notificationRepository = notificationRepository;
        }
        public async Task CheckBirthDay()
        {
            var users = _userManager.Users.ToList();
            var birthdayEmployees = await _employeeRepository.FindByCondition(e => e.DateOfBirth.HasValue &&
                          e.DateOfBirth.Value.Month == currentDateInNepal.Month &&
                          e.DateOfBirth.Value.Day == currentDateInNepal.Day);
            if (birthdayEmployees.Any())
            {
                foreach (var employee in birthdayEmployees.ToList())
                {
                    await SendBirthdayNotification(employee.Id, users?.FirstOrDefault(x=>x.Id == employee.UserId)?.FullName ?? "");
                }
            }
            var birthdayEmployeIds = birthdayEmployees?.Select(b => b.Id.ToString())?.ToList();
            var notificationToRemove = await _notificationRepository.FindByCondition(x => x.Source == Domain.Enum.NotificationSource.Birthday && !birthdayEmployeIds.Contains(x.SourceId));
            if(notificationToRemove.Any())
            {
                _notificationRepository.DeleteRange(notificationToRemove.ToList());
            }
            await _notificationRepository.SaveChanges();
        }
        private async Task SendBirthdayNotification(int employeeId, string employeeName)
        {
            var savedBirthdayNotifications = await _notificationRepository.FindByCondition(n => n.SourceId == employeeId.ToString() && n.Source == Domain.Enum.NotificationSource.Birthday);
            var userIds = _userManager.Users.Select(x => x.Id);
            if (!savedBirthdayNotifications.Any() && userIds.Any()) // add birthday notification only once.
            {
                string message = $"Today is {employeeName}’s Birthday! Wish him/her a great day!";
                await _hubContext.Clients.Users(userIds.ToList()).SendAsync("ReceiveNotification", message);
                var notifications = new List<Domain.Entities.Notifications>();
                foreach (var userId in userIds)
                {
                    notifications.Add(new Domain.Entities.Notifications
                    {
                        Title = $"Happy Birthday! {employeeName}",
                        Message = message,
                        UserId = userId,
                        NotificationType = Domain.Enum.NotificationType.Success,
                        Source = Domain.Enum.NotificationSource.Birthday,
                        SourceId = employeeId.ToString(),  // Link notification to specific employee
                        RedirectionUrl = null,
                        CreatedBy = userId
                    });
                }
                await _notificationRepository.AddRange(notifications);
            }
        }
    }
}
