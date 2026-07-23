using System.Drawing.Text;
using Microsoft.AspNetCore.SignalR;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.RealTimeCommunication;

namespace VertexERP.Service.Project
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IUtilizationRepository _utilizationRepository;
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly INotificationRepository _notificationRepository;

        public ProjectService(IProjectRepository projectRepository, IUtilizationRepository utilizationRepository, IHubContext<RealTimeCommunicationHub> hubContext, INotificationRepository notificationRepository)
        {
            _projectRepository = projectRepository;
            _utilizationRepository = utilizationRepository;
            _hubContext = hubContext;
            _notificationRepository = notificationRepository;
        }

        public async Task<PagedList<ProjectServiceDto>> FilterProject(BaseFilter filter, ProjectStatus? projectStatus)
        {
            var projects = await _projectRepository.FindAll();


            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                projects = projects.Where(project => project.ProjectName.ToLower().Contains(filter.SearchTerm.ToLower()));
            }

            if (projectStatus.HasValue)
            {
                projects = projects.Where(project => project.ProjectStatus.Equals(projectStatus));
            }

            int recordsTotal = projects.Count();

            var paginatedProjects = projects.OrderByDescending(p => p.Id)
                                            .Skip((filter.PageNumber - 1) * filter.PageSize)
                                            .Take(filter.PageSize)
                                            .ToList();

            var projectDtoList = paginatedProjects.Select(p => new ProjectServiceDto
            {
                Id = p.Id,
                Name = p.ProjectName,
                Description = p.ProjectDescription,
                Status = p.ProjectStatus,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Remarks = p.Remarks
            }).ToList();

            return new PagedList<ProjectServiceDto>(projectDtoList, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task<ProjectServiceDto> GetById(int id)
        {
            var project = await _projectRepository.GetById(id);
            if (project is null)
            {
                throw new BadRequestException("Project Not Found");
            }
            var projectDto = new ProjectServiceDto()
            {
                Id = project.Id,
                Name = project.ProjectName,
                Description = project.ProjectDescription,
                Status = project.ProjectStatus,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Remarks = project.Remarks,
            };

            return projectDto;
        }

        public async Task<string> CreateOrEditProject(ProjectServiceDto project, string loggedInUserId)
        {
            if (project.Id.HasValue && project.Id > 0)
            {
                return await UpdateProject(project, loggedInUserId);
            }
            return await CreateProject(project, loggedInUserId);
        }

        private async Task<string> UpdateProject(ProjectServiceDto project, string loggedInUserId)
        {
            var existingProject = await _projectRepository.GetById(project.Id.Value);
            if (existingProject == null)
            {
                throw new BadRequestException("No such project found");
            }

            if (existingProject.ProjectName != project.Name)
            {
                var projectWithSameName = (await _projectRepository.FindByCondition(p => p.ProjectName.Equals(project.Name))).FirstOrDefault();
                if (projectWithSameName != null)
                {
                    throw new BadRequestException("Project with that name already exists.");
                }
            }

            existingProject.ProjectName = project.Name;
            existingProject.ProjectDescription = project.Description;
            existingProject.ProjectStatus = project.Status;
            existingProject.Remarks = project.Remarks;
            existingProject.StartDate = project.StartDate;
            existingProject.EndDate = project.EndDate;
            existingProject.UpdatedBy = loggedInUserId;
            existingProject.UpdatedOn = DateTimeOffset.Now;

            await _projectRepository.Update(existingProject);
            await _projectRepository.SaveChanges();

            await SendNotifications(existingProject,
                await _utilizationRepository.GetUtilizationsByProjectId(project.Id.Value),
                loggedInUserId,
                "Project Update",
                $"Project {existingProject.ProjectName} has been updated.",
                Domain.Enum.NotificationSource.ProjectUpdation);

            return ($"Project {existingProject.ProjectName} has been updated.");
        }


        private async Task<string> CreateProject(ProjectServiceDto project, string loggedInUserId)
        {
            var projectWithSameName = (await _projectRepository.FindByCondition(p => p.ProjectName.Equals(project.Name) && p.ProjectStatus != ProjectStatus.Deleted)).FirstOrDefault();
            
            if (projectWithSameName != null)
            {
                throw new BadRequestException("Project with that name already exists.");
            }

            var newProject = new Domain.Entities.Project()
            {
                ProjectName = project.Name,
                ProjectDescription = project.Description,
                ProjectStatus = project.Status,
                StartDate = project.StartDate,
                Remarks = project.Remarks,
                EndDate = project.EndDate,
                CreatedBy = loggedInUserId,
                CreatedOn = DateTimeOffset.Now
            };

            await _projectRepository.Create(newProject);
            await _projectRepository.SaveChanges();

            return ($"{newProject.ProjectName} has been created.");
        }


        public async Task<string> DeleteProject(int id, string remarks, string loggedInUserId)
        {
            var project = await _projectRepository.GetById(id);

            if (project == null || project.ProjectStatus == ProjectStatus.Deleted)
            {
                throw new BadRequestException("Project Not Found.");
            }

            var utilizations = await _utilizationRepository.GetUtilizationsByProjectId(id);

            if (utilizations.Any())
            {
                throw new BadRequestException("Can't delete project with employees");
            }

            // Soft delete the project
            project.Remarks = remarks;
            project.ProjectStatus = ProjectStatus.Deleted;
            project.UpdatedBy = loggedInUserId;
            project.UpdatedOn = DateTimeOffset.Now;

            await _projectRepository.Update(project);
            await _projectRepository.SaveChanges();

            // Send notifications
            await SendNotifications(project, utilizations, loggedInUserId, "Project Deletion", $"Project {project.ProjectName} has been deleted.", Domain.Enum.NotificationSource.ProjectDeletion);

            return $"Project {project.ProjectName} has been deleted.";
        }

        private async Task SendNotifications(Domain.Entities.Project project, IEnumerable<Domain.Entities.Utilization> utilizations, string loggedInUserId,string title, string message, Domain.Enum.NotificationSource source)
        {
            if (!utilizations.Any()) return;

            var notifications = new List<Domain.Entities.Notifications>();

            foreach (var utilization in utilizations.Where(u => u.Employee?.UserId != null))
            {
                var userId = utilization.Employee.UserId;

                // Send real-time notification
                await _hubContext.Clients.User(userId)
                      .SendAsync("ReceiveNotification", message);

                notifications.Add(new Domain.Entities.Notifications()
                {
                    Title = title,
                    Message = message,
                    UserId = userId,
                    NotificationType = Domain.Enum.NotificationType.Alert,
                    Source = source,
                    SourceId = project.Id.ToString(),
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTimeOffset.Now
                });
            }

            foreach (var notification in notifications)
            {
                await _notificationRepository.Create(notification);
            }

            await _notificationRepository.SaveChanges();
        }

    }
}


