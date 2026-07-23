using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using VertexERP.Common.Attributes;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.ExitFeedbackForm;
using VertexERP.Service.RealTimeCommunication;

namespace VertexERP.Service.Resignation
{
    public class ResignationService(IResignationDetailRepository _resignationDetailRepository, IEmployeeRepository _employeeRepository, IHubContext<RealTimeCommunicationHub> _hubContext,
        ISupervisorRepository _supervisorRepository, INotificationRepository _notificationRepository, UserManager<ApplicationUser> _userManager,
        IExitFeedbackFormService _exitFormService, VertexERPDbContext _context) : IResignationService
    {
        public async Task<string> InitiateResignation(AddResignationDTO dto, string loggedInUserId)
        {
            var loggedInUser = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault() ?? throw new BadRequestException("Employee not found.");
            var existingResignation = (await _resignationDetailRepository.FindByCondition(r => r.EmployeeId == loggedInUser.Id)).FirstOrDefault();
            if (existingResignation != null)
            {
                throw new BadRequestException("Resignation has already been requested.");
            }
            var resignationDetail = new ResignationDetail()
            {
                EmployeeId = loggedInUser.Id,
                Reason = dto.Reason,
                LastDate = dto.LastDate,
                Status = Domain.Enum.ResignationStatus.Pending,
                CreatedBy = loggedInUserId,
                CreatedOn = DateTimeOffset.Now
            };
            await _resignationDetailRepository.Create(resignationDetail);
            await _resignationDetailRepository.SaveChanges();
            var supervisor = (await _supervisorRepository.FindByCondition(s => s.EmployeeId == loggedInUser.Id))
                .FirstOrDefault() ?? throw new BadRequestException("Supervisor not found.");
            var supervisorDetail = (await _employeeRepository.FindByCondition(e => e.Id == supervisor.SupervisorId)).FirstOrDefault();
            var message = $"{loggedInUser.User.FullName} has initiated resignation process.";
            await ResignationNotifications(new List<string> { supervisorDetail.UserId }, message, resignationDetail);
            var hrIds = (await _userManager.GetUsersInRoleAsync("HR")).Select(x => x.Id).ToList();
            await ResignationNotifications(hrIds, message, resignationDetail);
            var managerIds = (await _userManager.GetUsersInRoleAsync("Manager")).Select(x => x.Id).ToList();
            await ResignationNotifications(managerIds, message, resignationDetail);
            await _notificationRepository.SaveChanges();
            return ("Resignation process initiated successfully.");
        }

        public async Task<PagedList<ViewResignationDetailDTO>> MyApprovals(BaseFilter filter, bool isOngoing, string loggedInUserId)
        {
            var resignationDetails = new List<ResignationDetail>();
            var loggedInUser = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault() ?? throw new BadRequestException("Invalid User.");
            var role = (await _userManager.GetRolesAsync(loggedInUser.User)).First();
            if (role != RoleHelper.Employee)
            {
                resignationDetails = (await _resignationDetailRepository.FindAll())
               .Include(r => r.Employee)
                   .ThenInclude(r => r.User)
               .Include(r => r.Employee)
                   .ThenInclude(r => r.Department)
               .Include(r => r.Employee)
                   .ThenInclude(r => r.Designation)
               .ToList();
            }
            else
            {
                var employeeIdList = (await _supervisorRepository.FindByCondition(s => s.SupervisorId == loggedInUser.Id)).Select(s => s.EmployeeId).ToList();
                resignationDetails = (await _resignationDetailRepository.FindByCondition(r => employeeIdList.Contains(r.EmployeeId)))
                    .Include(r => r.Employee)
                        .ThenInclude(r => r.User)
                    .Include(r => r.Employee)
                        .ThenInclude(r => r.Department)
                    .Include(r => r.Employee)
                        .ThenInclude(r => r.Designation)
                    .ToList();
                if (isOngoing)
                {
                    resignationDetails = resignationDetails.Where(r => r.Status == ResignationStatus.Pending).ToList();
                }
                else
                {
                    resignationDetails = resignationDetails.Where(r => r.Status != ResignationStatus.Pending).ToList();
                }
            }
            var result = resignationDetails.Select(r => new ViewResignationDetailDTO()
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                EmployeeName = r.Employee.User.FullName,
                Reason = r.Reason,
                Department = r.Employee.Department.DepartmentName,
                Designation = r.Employee.Designation.Type,
                LastDate = r.LastDate,
                ApproverRemarks = r.ApproverRemarks,
                Status = role != RoleHelper.Employee && r.Employee.IsExitFeedbackInitiated ? "ExitFormSent" : Enum.GetName(typeof(ResignationStatus), r.Status),
                CreatedOnDate = DateOnly.FromDateTime(r.CreatedOn.Value.Date)
            }).ToList();
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                result = result.Where(x => x.EmployeeName.ToLower().Contains(filter.SearchTerm.ToLower()) || x.Department.ToLower().Contains(filter.SearchTerm.ToLower())).ToList();
            }
            int recordsTotal = result?.Count() ?? 0;
            var filteredData = result?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize)?.Take(filter.PageSize)?.ToList() ?? new List<ViewResignationDetailDTO>();
            return new PagedList<ViewResignationDetailDTO>(filteredData, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task<string> ResignationRequestApproval(ResignationApprovalDTO dto, string loggedInUserId)
        {
            if (dto.Status != ResignationStatus.Approved && dto.Status != ResignationStatus.Rejected)
            {
                throw new BadRequestException("Can either approve or reject.");
            }
            var resignationDetail = (await _resignationDetailRepository.FindByCondition(r => r.Id == dto.ResignationDetailId)).FirstOrDefault() ?? throw new BadRequestException("Resignation not initiated.");
            if (resignationDetail.Status != ResignationStatus.Pending)
            {
                throw new BadRequestException($"The request has already been {Enum.GetName(typeof(ResignationStatus), resignationDetail.Status)}.");
            }
            var supervisor = (await _supervisorRepository.FindByCondition(s => s.EmployeeId == resignationDetail.EmployeeId)).FirstOrDefault() ?? throw new BadRequestException("Supervisro not found.");
            var supervisorDetail = (await _employeeRepository.FindByCondition(e => e.Id == supervisor.SupervisorId)).FirstOrDefault();
            if (loggedInUserId != supervisorDetail?.UserId)
            {
                throw new BadRequestException("Only the employee's supervisor can perform the approval.");
            }
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    resignationDetail.Status = dto.Status;
                    resignationDetail.UpdatedBy = loggedInUserId;
                    resignationDetail.ApproverRemarks = dto.Remarks;
                    resignationDetail.UpdatedOn = DateTimeOffset.Now;
                    await _resignationDetailRepository.Update(resignationDetail);
                    await _resignationDetailRepository.SaveChanges();
                    if (dto.Status == ResignationStatus.Approved)
                    {
                        await _exitFormService.SendExitForm(resignationDetail.Id);
                    }
                    transaction.Commit();                 
                    return ($"Resignation Request has been {dto.Status}.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
        }

        private async Task ResignationNotifications(List<string> ids, string message, Domain.Entities.ResignationDetail resignationDetail)
        {
            if (ids.Count > 0)
            {
                await _hubContext.Clients.Users(ids)
                                       .SendAsync("ReceiveNotification", message);
                var hrList = new List<Domain.Entities.Notifications>();
                foreach (var id in ids)
                {
                    hrList.Add(new Domain.Entities.Notifications
                    {
                        Title = "Employee Resignation",
                        Message = message,
                        UserId = id,
                        NotificationType = Domain.Enum.NotificationType.Alert,
                        Source = Domain.Enum.NotificationSource.Resignation,
                        SourceId = resignationDetail.Id.ToString(),
                        RedirectionUrl = "api/resignation/my-approvals",
                        CreatedBy = resignationDetail.CreatedBy,
                        CreatedOn = DateTimeOffset.Now,
                    });
                }
                await _notificationRepository.AddRange(hrList);
            }
        }
    }
}
