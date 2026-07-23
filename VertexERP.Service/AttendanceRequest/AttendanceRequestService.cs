using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MimeKit;
using VertexERP.Common.Attributes;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.EmailService;
using VertexERP.Service.RealTimeCommunication;
using static VertexERP.Common.Attributes.AttendanceRequestHelper;

namespace VertexERP.Service.AttendanceRequest
{
    public class AttendanceRequestService : IAttendanceRequestService
    {
        private readonly IAttendanceRequestRepository _attendanceRequestRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IEmployeeLeaveRepository _employeeLeaveRepository;
        private readonly IEmployeeLeaveLogRepository _employeeLeaveLogRepository;
        private readonly IFiscalYearRepository _fiscalYearRepository;
        private readonly ILeaveManagementRepository _leaveManagementRepository;
        private readonly IEmployeeLeaveDatesRepository _employeeLeaveDatesRepository;
        private readonly VertexERPDbContext _vertexERPDbContext;
        private readonly IConfiguration _configuration;
        private readonly IEmailSender _emailSender;
        private readonly EmailConfiguration _emailConfiguration;
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly INotificationRepository _notificationRepository;

        public AttendanceRequestService(IAttendanceRequestRepository attendanceRequestRepository,
            IEmployeeRepository employeeRepository,
            UserManager<ApplicationUser> userManager,
            IHttpContextProvider httpContextProvider,
            IAttendanceRepository attendanceRepository,
            ILeaveTypeRepository leaveTypeRepository,
            IEmployeeLeaveRepository employeeLeaveRepository,
            IEmployeeLeaveLogRepository employeeLeaveLogRepository,
            IFiscalYearRepository fiscalYearRepository,
            ILeaveManagementRepository leaveManagementRepository,
            IEmployeeLeaveDatesRepository employeeLeaveDatesRepository,
            VertexERPDbContext vertexERPDbContext,
            IConfiguration configuration,
            IEmailSender emailSender,
            EmailConfiguration emailConfiguration,
            IHubContext<RealTimeCommunicationHub> hubContext,
            INotificationRepository notificationRepository)
        {
            _attendanceRequestRepository = attendanceRequestRepository;
            _employeeRepository = employeeRepository;
            _userManager = userManager;
            _httpContextProvider = httpContextProvider;
            _attendanceRepository = attendanceRepository;
            _leaveTypeRepository = leaveTypeRepository;
            _employeeLeaveRepository = employeeLeaveRepository;
            _employeeLeaveLogRepository = employeeLeaveLogRepository;
            _fiscalYearRepository = fiscalYearRepository;
            _leaveManagementRepository = leaveManagementRepository;
            _employeeLeaveDatesRepository = employeeLeaveDatesRepository;
            _vertexERPDbContext = vertexERPDbContext;
            _configuration = configuration;
            _emailSender = emailSender;
            _emailConfiguration = emailConfiguration;
            _hubContext = hubContext;
            _notificationRepository = notificationRepository;
        }

        public async Task<string> RequestAttendanceAdjustment(AttendanceRequestDTO requestDTO, string loggedInUserId)
        {
            var errors = new List<string>();
            var employeeDetail = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault() ?? throw new Exception("Employee not found.");
            var roles = await _userManager.GetRolesAsync(employeeDetail.User);


            var employeeLeaves = (await _employeeLeaveRepository.FindByCondition(el => el.EmployeeId == employeeDetail.Id && el.Status == LeaveStatus.Approved))
                .Include(e => e.EmployeeLeaveDates)
                .ToList();
            bool containsDate = employeeLeaves
                    .Any(el => el.EmployeeLeaveDates.Any(eld => eld.Date == requestDTO.Date));
            if (containsDate)
            {
                throw new Exception("Cannot request attendance adjustment request for leave days.");
            }
            var currentFiscalYear = (await _fiscalYearRepository.FindByCondition(f => f.IsCurrent)).FirstOrDefault() ?? throw new Exception("Current fiscal year not set.");
            await DaysValidation(requestDTO.Date, errors, currentFiscalYear);
            if (errors.Any())
            {
                throw new Exception(string.Join(",", errors));
            }
            if (requestDTO.AttendanceRequestId > 0)
            {
                var requestDetails = (await _attendanceRequestRepository.FindByCondition(ar => ar.Id == requestDTO.AttendanceRequestId)).FirstOrDefault() ?? throw new Exception("Attendance request not found.");
                var duplicateExists = (await _attendanceRequestRepository.FindByCondition(ar => ar.Id != requestDetails.Id && ar.EmployeeId == requestDetails.EmployeeId &&
                                       ar.Date == requestDTO.Date)).Any();
                if (duplicateExists) throw new Exception("Request has already made for the requested Date.");
                if (requestDetails.Status == AttendanceAdjustmentStatus.Pending || requestDetails.Status == AttendanceAdjustmentStatus.Edited)   
                {
                    requestDetails.Status = AttendanceAdjustmentStatus.Edited;
                    requestDetails.Date = requestDTO.Date;
                    requestDetails.PunchInTime = requestDTO.PunchInTime;
                    requestDetails.PunchOutTime = requestDTO.PunchOutTime;
                    requestDetails.Reason = requestDTO.Reason;
                    requestDetails.UpdatedBy = loggedInUserId;
                    requestDetails.UpdatedOn = DateTimeOffset.Now;
                    await _attendanceRequestRepository.Update(requestDetails);
                    await _attendanceRequestRepository.SaveChanges();
                    return ("Attendance request edited successfully");
                }
                throw new Exception("Cannot edit approved/rejected/cancelled requests.");
            }
            var attendanceRequestDetail = (await _attendanceRequestRepository.FindByCondition(ar => ar.Date == requestDTO.Date
                            && ar.EmployeeId == employeeDetail.Id
                            && ( ar.Status == AttendanceAdjustmentStatus.Pending || ar.Status == AttendanceAdjustmentStatus.Approved 
                            || ar.Status == AttendanceAdjustmentStatus.Rejected || ar.Status == AttendanceAdjustmentStatus.Edited))).FirstOrDefault();
            if (attendanceRequestDetail != null)
            {
                throw new Exception($"Request already made for date {requestDTO.Date}.");
            }
            var attendanceRequest = new Domain.Entities.AttendanceAdjustmentRequest()
            {
                EmployeeId = employeeDetail.Id,
                Date = requestDTO.Date,
                PunchInTime = requestDTO.PunchInTime,
                PunchOutTime = requestDTO.PunchOutTime,
                Reason = requestDTO.Reason,
                Status = Domain.Enum.AttendanceAdjustmentStatus.Pending,
                CreatedBy = loggedInUserId,
                CreatedOn = DateTimeOffset.Now
            };
            await _attendanceRequestRepository.Create(attendanceRequest);
            await _attendanceRequestRepository.SaveChanges();
            var emails = new List<string>();
            if (roles.Contains(RoleHelper.Manager))
            {
                var hrDetails = (await _userManager.GetUsersInRoleAsync("HR")).ToList();
                var hrIds = hrDetails.Select(x => x.Id).ToList();
                if (hrIds.Count() > 0)
                {
                    await _hubContext.Clients.Users(hrIds)
                                           .SendAsync("ReceiveNotification", "New Attendance Adjustment Request");
                }
                foreach (var hr in hrDetails)
                {
                    await _notificationRepository.Create(new Domain.Entities.Notifications()
                    {
                        Title = "Attendance Adjustment Request",
                        Message = $"{employeeDetail.User!.FullName} requested a attendance adjustment.",
                        UserId = hr.Id,
                        NotificationType = Domain.Enum.NotificationType.Alert,
                        Source = Domain.Enum.NotificationSource.AttendanceAdjustmentRequest,
                        SourceId = attendanceRequest.Id.ToString(),
                        RedirectionUrl = $"api/AttendanceRequest/{attendanceRequest.Id}",
                        CreatedBy = loggedInUserId
                    });
                    emails.Add(hr.Email);
                }
            }
            if (roles.Contains(RoleHelper.Employee))
            {
                var managerDetails = (await _userManager.GetUsersInRoleAsync("Manager")).ToList();
                var managerIds = managerDetails.Select(m => m.Id).ToList();
                if (managerIds.Count() > 0)
                {
                    await _hubContext.Clients.Users(managerIds)
                                           .SendAsync("ReceiveNotification", "New Attendance Adjustment Request");
                }
                foreach (var manager in managerDetails)
                {
                    await _notificationRepository.Create(new Domain.Entities.Notifications()
                    {
                        Title = "Attendance Adjustment Request",
                        Message = $"{employeeDetail.User!.FullName} requested a attendance adjustment.",
                        UserId = manager.Id,
                        NotificationType = Domain.Enum.NotificationType.Alert,
                        Source = Domain.Enum.NotificationSource.AttendanceAdjustmentRequest,
                        SourceId = attendanceRequest.Id.ToString(),
                        RedirectionUrl = $"api/AttendanceRequest/{attendanceRequest.Id}",
                        CreatedBy = loggedInUserId
                    });
                    emails.Add(manager.Email);
                }
            }
            emails.Add(employeeDetail.User.Email);
            await _notificationRepository.SaveChanges();
            _ = Task.Run(async () => await SendAttendanceAdjustmentRequestEmail(emails, attendanceRequest, employeeDetail.User.FullName, AttendanceAdjustmentStatus.Pending));
            return ("Attendance adjustment requested successful.");
        }

        private async Task SendAttendanceAdjustmentRequestEmail(List<string> emails, Domain.Entities.AttendanceAdjustmentRequest dto, string employeeName, AttendanceAdjustmentStatus status)
        {
            var frontEndUrl = _configuration["EmailSettings:FrontEndApplicationUrl"];
            var defaultUrl = frontEndUrl + "#/login";
            var message = new Message(emails, "Attendance Adjustment Request Notification", EmailContentHelper.GetEmailFoAttendanceAdjustmentRequest(dto, employeeName, status), null);
            var emailMessage = _emailSender.BuildEmail(message);
            emailMessage.From.Add(new MailboxAddress("", _emailConfiguration.From));
            await _emailSender.SendTemplatedEmailAsync(emailMessage);
        }
        private async Task DaysValidation(DateOnly date, List<string> errors, Domain.Entities.FiscalYear currentFiscalYear)
        {
            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                errors.Add($"Attendance adjustment request date lies in weekends. Weekends are not allowed in attendance adjustment requests.");
                return;
            }
            if (date < currentFiscalYear.StartDate || date > currentFiscalYear.EndDate)
            {
                errors.Add($"the date is outside the current fiscal year: {date}.");
                return;
            }
        }
        public async Task<AttendanceRequestResponse> GetAttendanceRequestDetails(int requestId)
        {
            var attendanceRequest = (await _attendanceRequestRepository.FindByCondition(ar => ar.Id == requestId)).FirstOrDefault() ?? throw new Exception("Attendance adjustment request not found.");
            var employeeDetail = (await _employeeRepository.FindByCondition(e => e.Id == attendanceRequest.EmployeeId)).Include(e => e.User).FirstOrDefault() ?? throw new Exception("Employee not found.");
            var approverDetail = (await _employeeRepository.FindByCondition(e => e.Id == attendanceRequest.ApproverId)).Include(e => e.User).FirstOrDefault() ?? null;
            var response = new AttendanceRequestResponse()
            {
                Id = attendanceRequest.Id,
                EmployeeId = attendanceRequest.EmployeeId,
                EmployeeName = employeeDetail?.User.FullName,
                Date = attendanceRequest.Date,
                PunchInTime = attendanceRequest.PunchInTime,
                PunchOutTime = attendanceRequest.PunchOutTime,
                Reason = attendanceRequest.Reason,
                ApproverId = attendanceRequest.ApproverId,
                ApproverName = approverDetail?.User.FullName,
                ApprovalRemarks = attendanceRequest.ApprovalRemarks,
                Status = attendanceRequest.Status,
                StatusName = Enum.GetName(typeof(AttendanceAdjustmentStatus), attendanceRequest.Status)
            };
            return response;
        }

        public async Task<AssetRequestPagedList<FilterAttendanceRequestResponse>> FilterMyRequest(BaseFilter filter, int? Status = null)
        {
            var user = await _userManager.FindByIdAsync(_httpContextProvider.GetCurrentUserId());
            var employeeDetail = (await _employeeRepository.FindByCondition(e => e.UserId == user.Id)).FirstOrDefault() ?? throw new Exception("User not found.");
            return await _attendanceRequestRepository.FilterMyRequests(filter, employeeDetail.Id, Status);
        }
        public async Task<AssetRequestPagedList<FilterAttendanceRequestResponse>> FilterMyApprovals(BaseFilter filter, int? Status = null)
        {
            var user = await _userManager.FindByIdAsync(_httpContextProvider.GetCurrentUserId());
            var employeeDetail = (await _employeeRepository.FindByCondition(e => e.UserId == user.Id)).FirstOrDefault() ?? throw new Exception("User not found.");
            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("HR") == true)
            {
                return await _attendanceRequestRepository.FilterMyApprovals(filter, employeeDetail.Id, new List<string> { RoleHelper.HR, RoleHelper.Manager }, Status);
            }
            return await _attendanceRequestRepository.FilterMyApprovals(filter, employeeDetail.Id, new List<string> { RoleHelper.Employee }, Status);
        }

        public async Task<string> AttendanceRequestApproval(AttendanceRequestApprovalDTO approvalDTO, string loggedInUserId)
        {
            var user = await _userManager.FindByIdAsync(loggedInUserId);
            var roles = await _userManager.GetRolesAsync(user);
            var attendanceRequest = new AttendanceAdjustmentRequest();
            var approverDetail = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).FirstOrDefault() ?? throw new Exception("Approver not found.");
            if (roles.Contains(RoleHelper.Manager))
            {
                attendanceRequest = (await _attendanceRequestRepository.FindByCondition(ar => ar.Id == approvalDTO.AttendanceRequestId)).FirstOrDefault() ?? throw new Exception("Attendance Adjustment Request not found.");
                if (attendanceRequest.EmployeeId == approverDetail.Id)
                {
                    throw new Exception("Cannot approve or reject own request.");
                }
            }
            else
            {
                var managerUserIds = (await _userManager.GetUsersInRoleAsync("Manager")).Select(x => x.Id).ToList();
                var managerIds = (await _employeeRepository.FindAll())
                  .Where(emp => managerUserIds.Contains(emp.UserId))
                  .Select(emp => emp.Id)
                  .ToList();
                attendanceRequest = (await _attendanceRequestRepository.FindByCondition(ar => ar.Id == approvalDTO.AttendanceRequestId)).FirstOrDefault() ?? throw new Exception("Attendance Adjustment Request not found.");
                if (!managerIds.Contains(attendanceRequest.EmployeeId))
                {
                    throw new Exception("HR can only approve or reject managers request.");
                }
            }
            var requesterDetail = (await _employeeRepository.FindByCondition(e => e.Id == attendanceRequest.EmployeeId)).Include(e => e.User).FirstOrDefault() ?? throw new Exception("Requester not found.");
            if (attendanceRequest.Status == AttendanceAdjustmentStatus.Approved || attendanceRequest.Status == AttendanceAdjustmentStatus.Rejected || attendanceRequest.Status == AttendanceAdjustmentStatus.Cancelled)
            {
                throw new Exception($"The request has already been {Enum.GetName(typeof(AttendanceAdjustmentStatus), attendanceRequest.Status)}.");
            }
            DateOnly createdOnDate = DateOnly.FromDateTime(attendanceRequest.CreatedOn.Value.DateTime);
            DateOnly currentDate = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            if (approvalDTO.Date != null && approvalDTO.Date < createdOnDate.AddDays(-10))
            {
                throw new Exception("Date can be only be changed for the past 10 days of the request created date.");
            }
            if (approvalDTO.Date >= currentDate)
            {
                throw new Exception("Cannot select today or future date.");
            }
            if (approvalDTO.Date != null)
            {
                var errors = new List<string>();
                var employeeLeaves = (await _employeeLeaveRepository.FindByCondition(el => el.EmployeeId == attendanceRequest.EmployeeId))
                        .Include(e => e.EmployeeLeaveDates)
                        .ToList();
                bool containsDate = employeeLeaves
                        .Any(el => el.EmployeeLeaveDates.Any(eld => eld.Date == approvalDTO.Date));
                if (containsDate)
                {
                    throw new Exception("Cannot request attendance adjustment request for leave days.");
                }
                var currentFiscalYear = (await _fiscalYearRepository.FindByCondition(f => f.IsCurrent)).FirstOrDefault() ?? throw new Exception("Current fiscal year not set.");
                await DaysValidation(approvalDTO.Date.Value, errors, currentFiscalYear);
                if (errors.Any())
                {
                    throw new Exception(string.Join(",", errors));
                }
            }
            using (var transaction = _vertexERPDbContext.Database.BeginTransaction())
            {
                try
                {
                    attendanceRequest.ApproverId = approverDetail.Id;
                    attendanceRequest.ApprovalRemarks = approvalDTO.Remarks;
                    attendanceRequest.Date = approvalDTO.Date ?? attendanceRequest.Date;
                    attendanceRequest.PunchInTime = approvalDTO.PunchInTime ?? attendanceRequest.PunchInTime;
                    attendanceRequest.PunchOutTime = approvalDTO.PunchOutTime ?? attendanceRequest.PunchOutTime;
                    attendanceRequest.Status = approvalDTO.Status;
                    attendanceRequest.UpdatedBy = loggedInUserId;
                    attendanceRequest.UpdatedOn = DateTimeOffset.Now;
                    await _attendanceRequestRepository.Update(attendanceRequest);
                    await _attendanceRequestRepository.SaveChanges();
                    if (approvalDTO.Status == AttendanceAdjustmentStatus.Approved)
                    {
                        await ApprovedAttendanceManagement(attendanceRequest, loggedInUserId);

                    }
                    if (approvalDTO.Status == AttendanceAdjustmentStatus.Rejected)
                    {
                        await RejectedAttendanceManagement(attendanceRequest, loggedInUserId, approverDetail.Id);
                    }
                    await _hubContext.Clients.User(requesterDetail.UserId)
                                           .SendAsync("ReceiveNotification", $"Attendance Adjustment Request {approvalDTO.Status}");
                    await _notificationRepository.Create(new Domain.Entities.Notifications()
                    {
                        Title = "Attendance Adjustment Request",
                        Message = approvalDTO.Status == AttendanceAdjustmentStatus.Approved ?
                                    $"Attendance adjustment Request with Id = {attendanceRequest.Id} has been approved." : $"Attendance adjustment Request with Id = {attendanceRequest.Id} has been rejected.",
                        UserId = requesterDetail.UserId,
                        NotificationType = Domain.Enum.NotificationType.Info,
                        Source = Domain.Enum.NotificationSource.AttendanceAdjustmentRequest,
                        SourceId = attendanceRequest.Id.ToString(),
                        RedirectionUrl = $"api/AttendanceRequest/{attendanceRequest.Id}",
                        CreatedBy = loggedInUserId
                    });
                    await _notificationRepository.SaveChanges();
                    _ = Task.Run(async () => await SendAttendanceAdjustmentRequestEmail(new List<string> { requesterDetail.User.Email }, attendanceRequest, requesterDetail.User.FullName, approvalDTO.Status));
                    transaction.Commit();
                    return ($"Attendance Adjustment Request {Enum.GetName(typeof(AttendanceAdjustmentStatus), approvalDTO.Status)}.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
        }

        private async Task ApprovedAttendanceManagement(AttendanceAdjustmentRequest attendanceRequest, string loggedInUserId)
        {
            var attendance = (await _attendanceRepository.FindByCondition(a => a.EmployeeId == attendanceRequest.EmployeeId))
                .AsEnumerable()
                .Where(a => a.PunchInTime.HasValue && DateOnly.FromDateTime(a.PunchInTime.Value.DateTime) == attendanceRequest.Date).FirstOrDefault();
            if (attendance == null)
            {
                var newAttendance = new Domain.Entities.Attendance()
                {
                    EmployeeId = attendanceRequest.EmployeeId,
                    PunchInTime = attendanceRequest.Date.ToDateTime(attendanceRequest.PunchInTime),
                    PunchOutTime = attendanceRequest.Date.ToDateTime(attendanceRequest.PunchOutTime),
                    PunchInRemarks = "Approved attendance adjustment.",
                    PunchOutRemarks = "Approved attendance adjustment.",
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTimeOffset.Now,
                };
                await _attendanceRepository.Create(newAttendance);
            }
            else
            {
                attendance.PunchOutTime = attendanceRequest.Date.ToDateTime(attendanceRequest.PunchOutTime);
                attendance.PunchOutRemarks = "Approved attendance adjustment.";
                attendance.UpdatedBy = loggedInUserId;
                attendance.UpdatedOn = DateTimeOffset.Now;
                await _attendanceRepository.Update(attendance);
            }
            await _attendanceRepository.SaveChanges();
        }
        private async Task RejectedAttendanceManagement(AttendanceAdjustmentRequest attendanceRequest, string loggedInUserId, int approverId)
        {
            var leaveTypes = (await _leaveTypeRepository.FindAll()).ToList();
            var leaveRequest = new EmployeeLeave()
            {
                EmployeeId = attendanceRequest.EmployeeId,
                LeaveTypeId = leaveTypes.Where(lt => lt.Name == LeaveTypeHelper.AnnualLeave).Select(lt => lt.Id).First(),
                LeaveReason = "Attendance adjustment request declined.",
                ApproverId = approverId,
                TotalDays = 1.00m,
                Status = LeaveStatus.Approved,
                Subject = "Attendance Adjustment Request",
                CreatedBy = loggedInUserId,
                CreatedOn = attendanceRequest.Date.ToDateTime(attendanceRequest.PunchInTime),
            };
            var remainingLeaves = await GetValidLeaveType(attendanceRequest.EmployeeId, leaveRequest.LeaveTypeId);
            if (leaveRequest.TotalDays > remainingLeaves)
            {
                leaveRequest.LeaveTypeId = leaveTypes.Where(lt => lt.Name == LeaveTypeHelper.CasualLeave).Select(lt => lt.Id).First();
                var remainingCasualLeaves = await GetValidLeaveType(attendanceRequest.EmployeeId, leaveRequest.LeaveTypeId);
                if (leaveRequest.TotalDays > remainingCasualLeaves)
                {
                    leaveRequest.LeaveTypeId = leaveTypes.Where(lt => lt.Name == LeaveTypeHelper.SickLeave).Select(lt => lt.Id).First();
                    var remainingSickLeaves = await GetValidLeaveType(attendanceRequest.EmployeeId, leaveRequest.LeaveTypeId);
                    if (leaveRequest.TotalDays > remainingSickLeaves)
                    {
                        throw new Exception("All allocated leaves are taken. Cannot process the leave request.");
                    }
                }
            }
            await _employeeLeaveRepository.Create(leaveRequest);
            await _employeeLeaveRepository.SaveChanges();
            var attendance = (await _attendanceRepository.FindByCondition(a => DateOnly.FromDateTime(a.PunchInTime.Value.Date) == attendanceRequest.Date)).FirstOrDefault();
            if (attendance != null)
            {
                await _attendanceRepository.Delete(attendance);
                await _attendanceRepository.SaveChanges();
            }
            var leaveDates = new EmployeeLeaveDates()
            {
                EmployeeLeaveId = leaveRequest.Id,
                Date = attendanceRequest.Date,
                CreatedBy = leaveRequest.CreatedBy,
                CreatedOn = leaveRequest.CreatedOn
            };
            await _employeeLeaveDatesRepository.Create(leaveDates);
            await _employeeLeaveDatesRepository.SaveChanges();
            var leaveRequestCreatedLog = new EmployeeLeaveLog()
            {
                LeaveId = leaveRequest.Id,
                ActionById = approverId,
                LeaveStatus = LeaveStatus.Pending,
                Remarks = "Attendance adjustment Request Rejected",
                CreatedBy = loggedInUserId,
                CreatedOn = leaveRequest.CreatedOn
            };
            await _employeeLeaveLogRepository.Create(leaveRequestCreatedLog);
            var leaveRequestRejectedLog = new EmployeeLeaveLog()
            {
                LeaveId = leaveRequest.Id,
                ActionById = approverId,
                LeaveStatus = LeaveStatus.Approved,
                Remarks = "Attendance adjustment Request Rejected",
                CreatedBy = loggedInUserId,
                CreatedOn = leaveRequest.CreatedOn
            };
            await _employeeLeaveLogRepository.Create(leaveRequestRejectedLog);
            await _employeeLeaveLogRepository.SaveChanges();
        }
        private async Task<decimal> GetValidLeaveType(int employeeId, int leaveTypeId)
        {
            var currentFiscalYear = (await _fiscalYearRepository.FindByCondition(f => f.IsCurrent)).FirstOrDefault() ?? throw new Exception("Cuurent fiscal year not set.");

            var totalLeaveTaken = await _employeeLeaveRepository.GetTotalLeaveTaken(
                employeeId,
                   leaveTypeId,
                   currentFiscalYear.StartDate,
                   currentFiscalYear.EndDate);
            var leavecongiguration = (await _leaveManagementRepository.FindByCondition(l => l.LeaveTypeId == leaveTypeId && currentFiscalYear.Id == l.FiscalYearId)).FirstOrDefault();
            var remainingLeaves = leavecongiguration.DaysAllocated - totalLeaveTaken;
            return remainingLeaves;
        }

        public async Task<string> CancelAttendanceRequest(int requestId, string loggedInUserId)
        {
            var employee = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault() ?? throw new Exception("Employee not found.");
            var roles = await _userManager.GetRolesAsync(employee.User);
            var attendanceRequest = (await _attendanceRequestRepository.FindByCondition(ar => ar.Id == requestId && ar.EmployeeId == employee.Id)).Include(ar => ar.Approver).FirstOrDefault() ?? throw new Exception("Attendance Adjustment Request not found.");
            if (attendanceRequest.Status != AttendanceAdjustmentStatus.Pending)
            {
                throw new Exception($"The request has already been {attendanceRequest.Status}.");
            }
            attendanceRequest.Status = AttendanceAdjustmentStatus.Cancelled;
            attendanceRequest.UpdatedBy = loggedInUserId;
            attendanceRequest.UpdatedOn = DateTimeOffset.Now;
            await _attendanceRequestRepository.Update(attendanceRequest);
            await _attendanceRequestRepository.SaveChanges();
            if (roles.Contains(RoleHelper.Manager))
            {
                var hrDetails = (await _userManager.GetUsersInRoleAsync("HR")).ToList();
                var hrIds = hrDetails.Select(x => x.Id).ToList();
                if (hrIds.Count() > 0)
                {
                    await _hubContext.Clients.Users(hrIds)
                                           .SendAsync("ReceiveNotification", "Attendance Adjustment Request Cancellation");
                }
                foreach (var hr in hrDetails)
                {
                    await _notificationRepository.Create(new Domain.Entities.Notifications()
                    {
                        Title = "Attendance Adjustment Request",
                        Message = $"Attendance adjustment Request with Id = {attendanceRequest.Id} has been cancelled.",
                        UserId = hr.Id,
                        NotificationType = Domain.Enum.NotificationType.Info,
                        Source = Domain.Enum.NotificationSource.AttendanceAdjustmentRequest,
                        SourceId = attendanceRequest.Id.ToString(),
                        RedirectionUrl = $"api/AttendanceRequest/{attendanceRequest.Id}",
                        CreatedBy = loggedInUserId
                    });
                }
            }
            if (roles.Contains(RoleHelper.Employee))
            {
                var managerDetails = (await _userManager.GetUsersInRoleAsync("Manager")).ToList();
                var managerIds = managerDetails.Select(m => m.Id).ToList();
                if (managerIds.Count() > 0)
                {
                    await _hubContext.Clients.Users(managerIds)
                                           .SendAsync("ReceiveNotification", "Attendance Adjustment Request Cancellation");
                }
                foreach (var manager in managerDetails)
                {
                    await _notificationRepository.Create(new Domain.Entities.Notifications()
                    {
                        Title = "Attendance Adjustment Request",
                        Message = $"Attendance adjustment Request with Id = {attendanceRequest.Id} has been cancelled.",
                        UserId = manager.Id,
                        NotificationType = Domain.Enum.NotificationType.Info,
                        Source = Domain.Enum.NotificationSource.AttendanceAdjustmentRequest,
                        SourceId = attendanceRequest.Id.ToString(),
                        RedirectionUrl = $"api/AttendanceRequest/{attendanceRequest.Id}",
                        CreatedBy = loggedInUserId
                    });
                }
            }
            await _notificationRepository.SaveChanges();
            return ($"Attendance Adjustment Request of Id = {requestId} has been cancelled.");
        }
    }
}
