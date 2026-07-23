using Amazon.S3.Model;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using MimeKit;
using MimeKit.Encodings;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.EmailService;
using VertexERP.Service.RealTimeCommunication;

namespace VertexERP.Service.Utilization
{
    public class UtilizationService : IUtilizationService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IUtilizationRepository _utilizationRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly INotificationRepository _notificationRepository;
        private readonly IConfiguration _configuration;
        private readonly IEmailSender _emailSender;
        private readonly EmailConfiguration _emailConfig;
        public UtilizationService(IUtilizationRepository utilizationRepository, IProjectRepository projectRepository, IEmployeeRepository employeeRepository, IHubContext<RealTimeCommunicationHub> hubContext, INotificationRepository notificationRepository, IConfiguration configuration, IEmailSender emailSender, EmailConfiguration emailConfig)
        {
            _projectRepository = projectRepository;
            _utilizationRepository = utilizationRepository;
            _employeeRepository = employeeRepository;
            _hubContext = hubContext;
            _notificationRepository = notificationRepository;
            _configuration = configuration;
            _emailSender = emailSender;
            _emailConfig = emailConfig;
        }

        public async Task<string> AddOrEditEmployees(int projectId, List<EmployeeAllocationDto> employeeAllocationDtos, string loggedInUserId, string? redirectionUrl)
        {
            // Check if project exists
            var project = (await _projectRepository.FindByCondition(p => p.Id == projectId && p.ProjectStatus == Domain.Enum.ProjectStatus.Ongoing))
                .AsNoTracking()
                .FirstOrDefault();

            if (project is null)
            {
                throw new BadRequestException("No such project found.");
            }

            // Get existing utilizations for the project
            var existingUtilizations = (await _utilizationRepository.FindByCondition(p => p.ProjectId == projectId && p.ReleasedOn == null))
                    .Include(e => e.Employee)
                        .ThenInclude(e => e.User)
                    .ToList();

            // Get employee IDs from the request
            var employeeIds = employeeAllocationDtos.Select(e => e.EmployeeId).ToList();

            // Get employee details
            var allEmployees = (await _employeeRepository.FindByCondition(e => employeeIds.Contains(e.Id))).Include(e => e.User).ToList();

            // Determine employees to remove (those currently in the project but not in the new list)
            var existingEmployeeIds = existingUtilizations.Select(u => u.EmployeeId).ToList();
            var toRemoveIds = existingEmployeeIds.Except(employeeIds).ToList();

            var employeeTotalUtilization = (await _utilizationRepository.FindByCondition(u => employeeIds.Contains(u.EmployeeId)))
                .Include(u => u.Project)
                .Where(u => u.Project.ProjectStatus == ProjectStatus.Ongoing)
                .ToList();
            // Process additions and updates
            foreach (var empAllocation in employeeAllocationDtos)
            {
                var employee = allEmployees.FirstOrDefault(e => e.Id == empAllocation.EmployeeId);
                if (employee == null)
                {
                    throw new BadRequestException($"No such employee found (ID: {empAllocation.EmployeeId}).");
                }

                // Calculate the total workload of the employee across projects
                double currentTotalWorkload = employeeTotalUtilization
                    .Where(u => u.EmployeeId == empAllocation.EmployeeId && u.ProjectId != projectId)
                    .Sum(u => u.PercentageAllocated);

                if (currentTotalWorkload + empAllocation.PercentageAllocated > 100)
                {
                    throw new BadRequestException($"Assignment failed: Employee {empAllocation.EmployeeId} exceeds allocation by {currentTotalWorkload + empAllocation.PercentageAllocated - 100}%.");
                }

                var utilization = existingUtilizations
                                       .FirstOrDefault(u => u.EmployeeId == empAllocation.EmployeeId);

                if (utilization != null) // Update existing allocation
                {
                    utilization.ReleasedOn = null;
                    utilization.PercentageAllocated = empAllocation.PercentageAllocated;
                    utilization.UpdatedBy = loggedInUserId;
                    utilization.UpdatedOn = DateTimeOffset.Now;
                    await _utilizationRepository.Update(utilization);
                    await _utilizationRepository.SaveChanges();
                }
                else // Add new allocation
                {
                    utilization = new Domain.Entities.Utilization
                    {
                        ProjectId = projectId,
                        EmployeeId = empAllocation.EmployeeId,
                        PercentageAllocated = empAllocation.PercentageAllocated,
                        AssignedOn = DateTimeOffset.Now,
                        CreatedBy = loggedInUserId,
                        CreatedOn = DateTimeOffset.Now
                    };
                    await _utilizationRepository.Create(utilization);
                    await _utilizationRepository.SaveChanges();
                }

                // Notify and email the user
                await NotifyUserAsync(employee.UserId, "Project Assignment", $"You have been assigned to project {project.ProjectName}.",
                                      Domain.Enum.NotificationType.Alert, Domain.Enum.NotificationSource.ProjectAssignment, projectId.ToString());

                _ = Task.Run(async () => await SendProjectUpdateEmail(new List<string> { employee.User.Email }, project, utilization, employee.User.FullName, true, redirectionUrl));
            }

            // Process removals
            foreach (var empId in toRemoveIds)
            {
                var utilization = existingUtilizations.FirstOrDefault(u => u.EmployeeId == empId);
                if (utilization != null)
                {
                    utilization.PercentageAllocated = 0;
                    utilization.ReleasedOn = DateTimeOffset.Now;
                    utilization.UpdatedBy = loggedInUserId;
                    utilization.UpdatedOn = DateTimeOffset.Now;
                    await _utilizationRepository.Update(utilization);
                    await _utilizationRepository.SaveChanges();

                    await NotifyUserAsync(utilization.Employee.UserId, "Project Unassignment", $"You have been unassigned to project {project.ProjectName}.",
                                          Domain.Enum.NotificationType.Alert, Domain.Enum.NotificationSource.ProjectUnassignment, projectId.ToString());

                    _ = Task.Run(async () => await SendProjectUpdateEmail(new List<string> { utilization.Employee.User.Email }, project, utilization, utilization.Employee.User.FullName, false, null));
                }
            }

            return "Employees Assigned Successfully";
        }


        public async Task RemoveEmployee(int projectId, int employeeId, string loggedInUserId)
        {
            var project = (await _projectRepository.GetById(projectId));
            if (project == null)
            {
                throw new BadRequestException("Project not found.");
            }
            var utilization = (await _utilizationRepository.FindByCondition(e => e.EmployeeId == employeeId && e.ProjectId == projectId && e.ReleasedOn == null)).Include(e => e.Employee).ThenInclude(e => e.User).FirstOrDefault();
            if (utilization == null)
            {
                throw new BadRequestException("No such employee Found");
            }
            utilization.ReleasedOn = DateTimeOffset.Now;
            utilization.UpdatedBy = loggedInUserId;
            utilization.UpdatedOn = DateTimeOffset.Now;
            await _utilizationRepository.Update(utilization);
            await _utilizationRepository.SaveChanges();
            await NotifyUserAsync(utilization.Employee.UserId, "Project Unassignment", $"Project {project.ProjectName} has been unassigned.", Domain.Enum.NotificationType.Alert, Domain.Enum.NotificationSource.ProjectUnassignment, project.Id.ToString());
            _ = Task.Run(async () => await SendProjectUpdateEmail(new List<string> { utilization.Employee.User.Email }, project, utilization, utilization.Employee.User.FullName, false, null));
        }

        public async Task<List<UtilizationResponseDto>> GetProjectEmployees(int projectId)
        {
            var employees = await _utilizationRepository.GetEmployeesByProject(projectId);
            if (employees.Count == 0)
            {
                return new List<UtilizationResponseDto>();
            }
            return employees;
        }

        public async Task<List<ProjectResponseDto>> GetEmployeeProjects(int employeeId)
        {
            var projects = await _utilizationRepository.GetProjectsByEmployee(employeeId);
            return projects;
        }

        private async Task NotifyUserAsync(string userId, string title, string message, Domain.Enum.NotificationType notificationType, Domain.Enum.NotificationSource source, string sourceId)
        {
            var notification = new Domain.Entities.Notifications()
            {
                Title = title,
                Message = message,
                UserId = userId,
                NotificationType = notificationType,
                Source = source,
                SourceId = sourceId,
                CreatedBy = userId,
                CreatedOn = DateTimeOffset.Now,
            };

            await _notificationRepository.Create(notification);
            await _notificationRepository.SaveChanges();

            await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", message);
        }

        private async Task SendProjectUpdateEmail(List<string> emails, Domain.Entities.Project project, Domain.Entities.Utilization utilization, string employeeName, bool isAssigned, string url)
        {
            var frontEndUrl = _configuration["EmailSettings:FrontEndApplicationUrl"];
            var defaultUrl = frontEndUrl + "#/login";
            var redirectingUrl = frontEndUrl + url;
            var message = new Message(emails, "Project Update Notification", EmailContentHelper.GetEmailForProjectUpdates(project, utilization, employeeName, isAssigned, url == null ? "" : redirectingUrl), null);
            var emailMessage = _emailSender.BuildEmail(message);
            emailMessage.From.Add(new MailboxAddress("", _emailConfig.From));
            await _emailSender.SendTemplatedEmailAsync(emailMessage);
        }
    }
}
