using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using VertexERP.Common.Attributes;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.AwsService;
using VertexERP.Service.EmailService;
using VertexERP.Service.RealTimeCommunication;

namespace VertexERP.Service.Vacancy
{
    public class VacancyService : IVacancyService
    {
        private readonly IVacancyRepository _vacancyRepository;
        private readonly IAwsService _awsService;
        private readonly IExperienceRepository _experienceRepository;
        private readonly IDesignationRepository _designationRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly INotificationRepository _notificationRepository;
        private readonly IVacancyReferralRepository _vacancyReferralRepository;
        private readonly EmailConfiguration _emailConfig;
        private readonly IEmailSender _emailSender;
        private readonly IEmployeeRepository _employeeRepository;

        public VacancyService(IVacancyRepository vacancyRepository, IAwsService awsService, IExperienceRepository experienceRepository,
            IDesignationRepository designationRepository, IDepartmentRepository departmentRepository, UserManager<ApplicationUser> userManager,
            IHubContext<RealTimeCommunicationHub> hubContext, INotificationRepository notificationRepository, IVacancyReferralRepository vacancyReferralRepository,
            EmailConfiguration emailConfig, IEmailSender emailSender, IEmployeeRepository employeeRepository)
        {
            _vacancyRepository = vacancyRepository;
            _awsService = awsService;
            _experienceRepository = experienceRepository;
            _designationRepository = designationRepository;
            _departmentRepository = departmentRepository;
            _userManager = userManager;
            _hubContext = hubContext;
            _notificationRepository = notificationRepository;
            _vacancyReferralRepository = vacancyReferralRepository;
            _emailConfig = emailConfig;
            _emailSender = emailSender;
            _employeeRepository = employeeRepository;
        }
        public async Task<string> CreateOrEdit(VacancyDTO dto, string loggedInUserId)
        {
            var designation = await _designationRepository.GetById(dto.DesignationId) ?? throw new Exception("Designation not found.");
            var department = await _departmentRepository.GetById(dto.DepartmentId) ?? throw new Exception("Department not found.");
            var guid = Guid.NewGuid();
            var s3BucketFilePath = string.Empty;
            if (dto.Id > 0)
            {
                var existingVacancy = _vacancyRepository.FindByCondition(x => x.Id == dto.Id && x.IsDeleted == false).Result.FirstOrDefault();
                if (existingVacancy == null)
                {
                    throw new KeyNotFoundException("Vacancy not found.");
                }
                if (dto.File != null)
                {
                    s3BucketFilePath = "Vacancies/" + dto.JobTitle + "/" + guid.ToString() + "_" + Path.GetFileName(dto.File.FileName);
                    await _awsService.UploadFileAsync(dto.File, s3BucketFilePath);
                    existingVacancy.FileUrl = s3BucketFilePath;
                }
                else
                {
                    existingVacancy.FileUrl = existingVacancy.FileUrl;
                }
                existingVacancy.JobTitle = dto.JobTitle;
                existingVacancy.DesignationId = dto.DesignationId;
                existingVacancy.DepartmentId = dto.DepartmentId;
                existingVacancy.Description = dto.Description;
                existingVacancy.Experience = dto.Experience;
                existingVacancy.NumberOfOpenings = dto.NumberOfOpenings;
                existingVacancy.DeadLine = dto.Deadline;
                existingVacancy.UpdatedBy = loggedInUserId;
                existingVacancy.UpdatedOn = DateTimeOffset.Now;
                await _vacancyRepository.Update(existingVacancy);
                await _vacancyRepository.SaveChanges();
                var notification = (await _notificationRepository.FindByCondition(n => n.Source == Domain.Enum.NotificationSource.VacancyAnnoucement && n.SourceId == dto.Id.ToString())).OrderByDescending(n => n.CreatedOn).FirstOrDefault();
                if (notification != null)
                {
                    notification.RedirectionUrl = "";
                    notification.UpdatedBy = loggedInUserId;
                    await _notificationRepository.Update(notification);
                    await _notificationRepository.SaveChanges();
                }
                return ($"Vacancy of Id={existingVacancy.Id} has been updated.");
            }
            if (dto.File != null)
            {
                s3BucketFilePath = "Vacancies/" + dto.JobTitle + "/" + guid.ToString() + "_" + Path.GetFileName(dto.File.FileName);
                await _awsService.UploadFileAsync(dto.File, s3BucketFilePath);
            }
            var vacancy = new Domain.Entities.Vacancy()
            {
                JobTitle = dto.JobTitle,
                DesignationId = dto.DesignationId,
                DepartmentId = dto.DepartmentId,
                Description = dto.Description,
                Experience = dto.Experience,
                NumberOfOpenings = dto.NumberOfOpenings,
                DeadLine = dto.Deadline,
                FileUrl = s3BucketFilePath,
                CreatedBy = loggedInUserId,
                CreatedOn = DateTimeOffset.Now
            };
            await _vacancyRepository.Create(vacancy);
            await _vacancyRepository.SaveChanges();
            return ($"{vacancy.JobTitle} vacancy has been created.");
        }

        public async Task<string> Delete(int Id, string loggedInUserId)
        {
            var vacancy = (await _vacancyRepository.FindByCondition(x => x.Id == Id && x.IsDeleted == false)).FirstOrDefault();
            if (vacancy == null)
            {
                return ("Vacancy not found.");
            }
            vacancy.UpdatedBy = loggedInUserId;
            vacancy.UpdatedOn = DateTimeOffset.Now;
            vacancy.IsDeleted = true;
            await _vacancyRepository.Update(vacancy);
            await _vacancyRepository.SaveChanges();
            var notifications = (await _notificationRepository.FindByCondition(n => n.SourceId == vacancy.Id.ToString() && n.Source == NotificationSource.VacancyAnnoucement)).ToList();
            if (notifications != null)
            {
                var notificationLists = new List<Domain.Entities.Notifications>();
                foreach (var notification in notifications)
                {
                    notificationLists.Add(notification);
                }
                _notificationRepository.DeleteRange(notificationLists);
                await _notificationRepository.SaveChanges();
            }
            return ($"Vacancy for {vacancy.JobTitle} has been deleted.");
        }

        public async Task<PagedList<VacancyResponse>> FilterVacancy(BaseFilter filter, string loggedInUserId)
        {
            var employee = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault();
            var role = (await _userManager.GetRolesAsync(employee.User)).First();
            DateOnly dateOnly = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            // Construct base query with necessary includes
            var query = (await _vacancyRepository
                .FindByCondition(x => x.IsDeleted == false))
                .Include(x => x.Department)
                .Include(x => x.Designation)
                .Include(x => x.VacancyReferalls)
                .AsQueryable();
            // Apply search term filter
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(x =>
                    (searchTerm == "expired" && DateOnly.FromDateTime(x.DeadLine.DateTime) < dateOnly) ||
                    (searchTerm == "active" && DateOnly.FromDateTime(x.DeadLine.DateTime) >= dateOnly) ||
                    x.JobTitle.ToLower().Contains(searchTerm) ||
                    x.Department.DepartmentName.ToLower().Contains(searchTerm) ||
                    x.Designation.Type.ToLower().Contains(searchTerm)
                );
            }
            // Get total record count before applying pagination
            int recordsTotal = await query.CountAsync();
            // Apply pagination and ordering
            var pagedVacancies = query
                .OrderByDescending(x => x.DeadLine)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .AsEnumerable()
                .Select(vacancy => new VacancyResponse
                {
                    Id = vacancy.Id,
                    JobTitle = vacancy.JobTitle,
                    DesignationId = vacancy.DesignationId,
                    Designation = vacancy.Designation.Type,
                    DepartmentId = vacancy.DepartmentId,
                    Department = vacancy.Department.DepartmentName,
                    Deadline = vacancy.DeadLine,
                    Experience = vacancy.Experience,
                    NumberOfOpenings = vacancy.NumberOfOpenings,
                    Description = vacancy.Description,
                    FileUrl = vacancy.FileUrl,
                    PostedOn = vacancy.CreatedOn,
                    CreatedBy = vacancy.CreatedBy,
                    Status = DateOnly.FromDateTime(vacancy.DeadLine.DateTime) < dateOnly ? "Expired" : "Active",
                    Applicants = vacancy.VacancyReferalls.Count,
                    InterviewerId = vacancy.InterviewerId                  
                }).ToList();
            if (role == RoleHelper.Employee)
            {
                pagedVacancies = pagedVacancies
                    .Where(pv => pv.Status == "Active" ||
                                 (pv.Status == "Expired" && query
                                     .FirstOrDefault(v => v.Id == pv.Id)?
                                     .VacancyReferalls.Any(referral => referral.ReferredBy == employee.Id) == true || pv.InterviewerId == employee.Id))
                    .ToList();
            }
            foreach (var vacancy in pagedVacancies)
            {
                if (!string.IsNullOrWhiteSpace(vacancy.FileUrl))
                {
                    vacancy.FileUrl = await _awsService.GetDocumentUrl(vacancy.FileUrl);
                }
            }
            return new PagedList<VacancyResponse>(pagedVacancies, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task<VacancyResponse> GetById(int Id)
        {
            DateOnly dateOnly = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            var vacancy = (await _vacancyRepository.FindByCondition(x => x.Id == Id && x.IsDeleted == false)).FirstOrDefault() ?? throw new Exception("Vacancy not found.");
            var designation = (await _designationRepository.FindByCondition(x => x.Id == vacancy.DesignationId)).FirstOrDefault() ?? throw new Exception("Designation not found.");
            var department = (await _departmentRepository.FindByCondition(x => x.Id == vacancy.DepartmentId)).FirstOrDefault() ?? throw new Exception("Department not found.");
            var vacancyReferrals = (await _vacancyReferralRepository.FindByCondition(vr => vr.VacancyId == Id)).ToList();
            string signedUrl = null;
            if (!string.IsNullOrWhiteSpace(vacancy.FileUrl))
            {
                signedUrl = await _awsService.GetDocumentUrl(vacancy.FileUrl);
            }
            return new VacancyResponse
            {
                Id = vacancy.Id,
                JobTitle = vacancy.JobTitle,
                DesignationId = vacancy.DesignationId,
                Designation = designation.Type,
                DepartmentId = vacancy.DepartmentId,
                Department = department.DepartmentName,
                Deadline = vacancy.DeadLine,
                Experience = vacancy.Experience,
                NumberOfOpenings = vacancy.NumberOfOpenings,
                Description = vacancy.Description,
                FileUrl = signedUrl,
                PostedOn = vacancy.CreatedOn,
                Status = DateOnly.FromDateTime(vacancy.DeadLine.DateTime) < dateOnly ? "Expired" : "Active",
                Applicants = vacancyReferrals.Count()
            };
        }

        public async Task<List<VacancyResponse>> GetEndingVacancies()
        {
            DateOnly dateOnly = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            var endedVacancies = (await _vacancyRepository.FindByCondition(v => DateOnly.FromDateTime(v.DeadLine.Date) == dateOnly || DateOnly.FromDateTime(v.DeadLine.Date) == dateOnly.AddDays(-1) && !v.IsDeleted)).Select(x => new VacancyResponse
            {
                Id = x.Id,
                JobTitle = x.JobTitle,
                DesignationId = x.DesignationId,
                DepartmentId = x.DepartmentId,
                Deadline = x.DeadLine,
                Experience = x.Experience,
                NumberOfOpenings = x.NumberOfOpenings,
                Description = x.Description,
                PostedOn = x.CreatedOn,
                CreatedBy = x.CreatedBy,
                Status = DateOnly.FromDateTime(x.DeadLine.DateTime) < dateOnly ? "Expired" : "Active"
            }).ToList();
            var designationIds = endedVacancies.Select(x => x.DesignationId).Distinct();
            var departmentIds = endedVacancies.Select(x => x.DepartmentId).Distinct();
            var designations = (await _designationRepository.FindByCondition(x => designationIds.Contains(x.Id))).Select(x => new
            {
                Id = x.Id,
                Title = x.Type
            }).ToList();
            var departments = (await _departmentRepository.FindByCondition(x => departmentIds.Contains(x.Id))).Select(x => new
            {
                Id = x.Id,
                Title = x.DepartmentName
            }).ToList();

            foreach (var vacancy in endedVacancies)
            {
                string signedUrl = !string.IsNullOrWhiteSpace(vacancy.FileUrl) ? await _awsService.GetDocumentUrl(vacancy.FileUrl) : null;
                vacancy.FileUrl = signedUrl;
                vacancy.Designation = designations.Where(d => d.Id == vacancy.DesignationId).Select(x => x.Title).FirstOrDefault();
                vacancy.Department = departments.Where(d => d.Id == vacancy.DepartmentId).Select(x => x.Title).FirstOrDefault();
            }
            return endedVacancies;
        }

        public async Task NotifyEndedVacancies(List<VacancyResponse> vacancyResponses)
        {
            DateOnly dateOnly = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            foreach (var response in vacancyResponses)
            {
                var deadline = DateOnly.FromDateTime(response.Deadline.DateTime);
                if (deadline == dateOnly)
                {
                    var hasNotification = (await _notificationRepository.FindByCondition(n => n.SourceId == response.Id.ToString() && n.Title == "Vacancy expiring"))
                        .Where(n => DateOnly.FromDateTime(n.CreatedOn.Value.Date) == dateOnly)
                        .Any();
                    if (hasNotification) continue;
                    await EndedVacancyNotification($"{response.JobTitle} vacancy is ending today.", response);
                    continue;
                }
                else if (deadline == dateOnly.AddDays(-1))
                {
                    var hasNotification = (await _notificationRepository.FindByCondition(n => n.SourceId == response.Id.ToString() && n.Title == "Vacancy expired"))
                        .Where(n => DateOnly.FromDateTime(n.CreatedOn.Value.Date) == dateOnly)
                        .Any();
                    if (hasNotification) continue;
                    await EndedVacancyNotification($"{response.JobTitle} vacancy has expired.", response, true);
                    continue;
                }
            }
        }

        private async Task EndedVacancyNotification(string message, VacancyResponse vacancy, bool isExpired = false)
        {
            var hrDetails = (await _userManager.GetUsersInRoleAsync("HR")).ToList();
            var hrIds = hrDetails.Select(h => h.Id).ToList();
            if (hrIds.Count() > 0)
            {
                await _hubContext.Clients.Users(hrIds)
                                       .SendAsync("ReceiveNotification", message);
                var hrList = new List<Domain.Entities.Notifications>();
                foreach (var hrId in hrIds)
                {
                    hrList.Add(new Domain.Entities.Notifications
                    {
                        Title = isExpired ? "Vacancy expired" : "Vacancy expiring",
                        Message = message,
                        UserId = hrId,
                        NotificationType = isExpired ? Domain.Enum.NotificationType.Info : Domain.Enum.NotificationType.Alert,
                        Source = Domain.Enum.NotificationSource.VacancyAnnoucement,
                        SourceId = vacancy.Id.ToString(),
                        RedirectionUrl = $"api/Vacancy/{vacancy.Id}",
                        CreatedBy = vacancy.CreatedBy
                    });
                    _ = Task.Run(async () => await SendVacancyExpiryEmail(vacancy, hrDetails.FirstOrDefault(h => h.Id == hrId)?.Email, isExpired));
                }
                await _notificationRepository.AddRange(hrList);
                await _notificationRepository.SaveChanges();
            }
        }

        private async Task SendVacancyExpiryEmail(VacancyResponse dto, string email, bool isExpired)
        {
            var message = new Message(new string[] { email }, "Vacancy Expiry Notification", EmailContentHelper.GetEmailForVacancyExpiry(dto, isExpired), null);
            var emailMessage = _emailSender.BuildEmail(message);
            emailMessage.From.Add(new MailboxAddress("", _emailConfig.From));
            await _emailSender.SendTemplatedEmailAsync(emailMessage);
        }
    }
}


