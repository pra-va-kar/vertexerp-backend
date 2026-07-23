using System;
using System.Net;
using Amazon.S3.Model;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Configuration;
using MimeKit;
using VertexERP.Common.Attributes;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.AwsService;
using VertexERP.Service.EmailService;
using VertexERP.Service.RealTimeCommunication;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VertexERP.Service.EmployeeLeaveRequest
{
    public class EmployeeLeaveRequestService : IEmployeeLeaveRequestService
    {
        private readonly IEmployeeLeaveLogRepository _employeeLeaveLogRepository;
        private readonly IEmployeeLeaveRepository _employeeLeaveRepository;
        private readonly IMapper _mapper;
        private readonly IAwsService _awsService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IDesignationRepository _designationRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IFiscalYearRepository _fiscalYearRepository;
        private readonly ILeaveManagementRepository _leaveManagementRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly INotificationRepository _notificationRepository;
        private readonly ILunchOrderRepository _lunchOrderRepository;
        private readonly IEmailSender _emailSender;
        private readonly EmailConfiguration _emailConfig;
        private readonly IConfiguration _configuration;
        private readonly IEmployeeLeaveDatesRepository _employeeLeaveDatesRepository;
        private readonly VertexERPDbContext _dbContext;

        public EmployeeLeaveRequestService(IEmployeeLeaveLogRepository employeeLeaveLogRepository,
            IEmployeeLeaveRepository employeeLeaveRepository,
            IMapper mapper, IEmployeeRepository employeeRepository,
            IAwsService awsService,
            UserManager<ApplicationUser> userManager,
            IDepartmentRepository departmentRepository,
            IDesignationRepository designationRepository,
            ILeaveTypeRepository leaveTypeRepository,
            IFiscalYearRepository fiscalYearRepository,
            ILeaveManagementRepository leaveManagementRepository,
            IHubContext<RealTimeCommunicationHub> hubContext,
            INotificationRepository notificationRepository,
            ILunchOrderRepository lunchOrderRepository,
            IEmailSender emailSender,
            EmailConfiguration emailConfig,
            IConfiguration configuration,
            IEmployeeLeaveDatesRepository employeeLeaveDatesRepository,
            VertexERPDbContext dbContext
            )
        {
            _employeeLeaveLogRepository = employeeLeaveLogRepository;
            _employeeLeaveRepository = employeeLeaveRepository;
            _employeeRepository = employeeRepository;
            _mapper = mapper;
            _awsService = awsService;
            _userManager = userManager;
            _departmentRepository = departmentRepository;
            _designationRepository = designationRepository;
            _leaveTypeRepository = leaveTypeRepository;
            _fiscalYearRepository = fiscalYearRepository;
            _leaveManagementRepository = leaveManagementRepository;
            _hubContext = hubContext;
            _notificationRepository = notificationRepository;
            _lunchOrderRepository = lunchOrderRepository;
            _emailSender = emailSender;
            _emailConfig = emailConfig;
            _configuration = configuration;
            _employeeLeaveDatesRepository = employeeLeaveDatesRepository;
            _dbContext = dbContext;
        }
        public async Task RequestLeave(EmployeeLeaveRequestDto employeeLeaveRequestDto, List<string> errors)
        {
            try
            {
                var employeeLeave = _mapper.Map<EmployeeLeave>(employeeLeaveRequestDto);
                var employee = await (await _employeeRepository.FindByCondition(e => e.UserId == employeeLeaveRequestDto.UserId)).Include(e => e.User).FirstOrDefaultAsync();
                if (employee == null)
                {
                    errors.Add("Employee not found.");
                    return;
                }
                var leaveType = (await _leaveTypeRepository.FindByCondition(lt => lt.Id == employeeLeaveRequestDto.LeaveTypeId)).FirstOrDefault();
                if (employeeLeaveRequestDto.AttachmentFile != null)
                {
                    var guid = Guid.NewGuid();
                    var s3BucketFilePath = "LeaveRequests/" + employee.User.FullName + "/" + guid.ToString() + "_" + Path.GetFileName(employeeLeaveRequestDto.AttachmentFile.FileName);
                    var uploadResponse = await _awsService.UploadFileAsync(employeeLeaveRequestDto.AttachmentFile, s3BucketFilePath);
                    if (uploadResponse.Status != HttpStatusCode.OK)
                    {
                        errors.Add("Attachment upload failed");
                        return;
                    }
                    employeeLeaveRequestDto.AttachmentUrl = s3BucketFilePath;
                }
                employeeLeave.EmployeeId = employee.Id;
                var leaveTypeExists = await _employeeLeaveRepository.CheckLeaveTypeExists(employeeLeave.LeaveTypeId);
                if (!leaveTypeExists)
                {
                    errors.Add("Invalid leave type selected.");
                    return;
                }
                var currentFiscalYear = (await _fiscalYearRepository.FindByCondition(f => f.IsCurrent)).FirstOrDefault();
                if (currentFiscalYear == null)
                {
                    errors.Add("Current fiscal year has not been set.");
                    return;
                }
                await DaysValidation(employeeLeaveRequestDto.LeaveDates, errors, employee.Id, employeeLeave, currentFiscalYear);
                if (errors.Any())
                {
                    return;
                }
                var leaveDates = employeeLeaveRequestDto.LeaveDates;

                decimal totalDays = leaveDates.Count;
                if (employeeLeaveRequestDto.IsHalfDay == true)
                {
                    totalDays = 0.5m;
                }
                var totalLeaveTaken = await _employeeLeaveRepository.GetTotalLeaveTaken(
                    employee.Id,
                    employeeLeaveRequestDto.LeaveTypeId,
                    currentFiscalYear.StartDate,
                    currentFiscalYear.EndDate);
                var leavecongiguration = (await _leaveManagementRepository.FindByCondition(l => l.LeaveTypeId == employeeLeaveRequestDto.LeaveTypeId && currentFiscalYear.Id == l.FiscalYearId)).FirstOrDefault();
                var remainingLeaves = leavecongiguration.DaysAllocated - totalLeaveTaken;
                if (totalDays > remainingLeaves)
                {
                    errors.Add($"You have requested {totalDays - remainingLeaves} day/days more than the allocated leave.");
                    return;
                }
                employeeLeave.TotalDays = totalDays;
                employeeLeave.HalfDayShift = employeeLeaveRequestDto.HalfDayType;
                var leaveDatesEntities = leaveDates.Select(d => new EmployeeLeaveDates
                {
                    Date = d,
                    EmployeeLeave = employeeLeave
                }).ToList();

                employeeLeave.EmployeeLeaveDates = leaveDatesEntities;
                await _employeeLeaveRepository.Create(employeeLeave);
                await _employeeLeaveRepository.SaveChanges();
                await _employeeLeaveLogRepository.Create(new EmployeeLeaveLog()
                {
                    LeaveId = employeeLeave.Id,
                    LeaveStatus = LeaveStatus.Pending,
                    ActionById = employeeLeave.EmployeeId,
                    Remarks = LeaveStatusStrings.Pending,
                });
                await _employeeLeaveLogRepository.SaveChanges();
                var hrDetails = (await _userManager.GetUsersInRoleAsync("HR")).ToList();
                var hrIds = hrDetails.Select(x => x.Id).ToList();
                if (hrIds.Count() > 0)
                {
                    await _hubContext.Clients.Users(hrIds)
                                           .SendAsync("ReceiveNotification", "New Leave Request");
                }
                var managerDetails = (await _userManager.GetUsersInRoleAsync("Manager")).ToList();
                var managerIds = managerDetails.Select(m => m.Id).ToList();
                if (managerIds.Count() > 0)
                {
                    await _hubContext.Clients.Users(managerIds)
                                           .SendAsync("ReceiveNotification", "New Leave Request");
                }
                var user = await _userManager.FindByIdAsync(employeeLeaveRequestDto.UserId!);
                var employeeLeaveDetails = (await _employeeLeaveRepository.FindByCondition(el => el.Id == employeeLeave.Id)).Include(el => el.LeaveType).Include(el => el.EmployeeLeaveDates).FirstOrDefault();
                var emails = new List<string>();
                foreach (var hr in hrDetails)
                {
                    await _notificationRepository.Create(new Domain.Entities.Notifications()
                    {
                        Title = "Leave Request",
                        Message = $"{user!.FullName} requested a leave",
                        UserId = hr.Id,
                        NotificationType = Domain.Enum.NotificationType.Alert,
                        Source = Domain.Enum.NotificationSource.LeaveRequest,
                        SourceId = employeeLeave.Id.ToString(),
                        RedirectionUrl = $"api/EmployeeLeaveRequest/{employeeLeave.Id}",
                        CreatedBy = employeeLeaveRequestDto.UserId
                    });
                    emails.Add(hr.Email);
                }
                foreach (var manager in managerDetails)
                {
                    await _notificationRepository.Create(new Domain.Entities.Notifications()
                    {
                        Title = "Leave Request",
                        Message = $"{user!.FullName} requested a leave",
                        UserId = manager.Id,
                        NotificationType = Domain.Enum.NotificationType.Alert,
                        Source = Domain.Enum.NotificationSource.LeaveRequest,
                        SourceId = employeeLeave.Id.ToString(),
                        RedirectionUrl = $"api/EmployeeLeaveRequest/{employeeLeave.Id}",
                        CreatedBy = employeeLeaveRequestDto.UserId
                    });
                    emails.Add(manager.Email);
                }
                emails.Add(employee.User.Email);

                _ = Task.Run(async () => await SendLeaveRequestEmail(emails, employeeLeaveDetails, employee.User.FullName, employeeLeaveRequestDto.RedirectingUrl));
                await _notificationRepository.SaveChanges();
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }
        }
        private async Task<decimal> CalculateWorkingDays(List<DateOnly> leaveDates)
        {
            return await Task.FromResult(leaveDates.Count(date => date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday));
        }
        private async Task SendLeaveRequestEmail(List<string> emails, Domain.Entities.EmployeeLeave dto, string employeeName, string url, LeaveStatus leaveStatus = LeaveStatus.Pending)
        {
            var frontEndUrl = _configuration["EmailSettings:FrontEndApplicationUrl"];
            var defaultUrl = frontEndUrl + "#/login";
            var redirectingUrl = frontEndUrl + url;
            var message = new Message(emails, "Leave Request Notification", EmailContentHelper.GetEmailForLeaveRequest(dto, employeeName, url == null ? defaultUrl : redirectingUrl, leaveStatus), null);
            var emailMessage = _emailSender.BuildEmail(message);
            emailMessage.From.Add(new MailboxAddress("", _emailConfig.From));
            await _emailSender.SendTemplatedEmailAsync(emailMessage);
        }

        private async Task DaysValidation(List<DateOnly> dates, List<string> errors, int employeeId, EmployeeLeave employeeLeave, Domain.Entities.FiscalYear currentFiscalYear)
        {
            var weekendDays = dates
                    .Where(date => date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday);
            if (weekendDays.Any())
            {
                errors.Add($"Leave request includes weekend days: {string.Join(", ", weekendDays)}. Weekends are not allowed in leave requests.");
                return;
            }
            var leaveDates = dates;
            var invalidDates = leaveDates.Where(d => d < currentFiscalYear.StartDate || d > currentFiscalYear.EndDate).ToList();

            if (invalidDates.Any())
            {
                errors.Add($"Some dates are outside the current fiscal year: {string.Join(", ", invalidDates)}.");
                return;
            }
            var pendingLeaves = await _employeeLeaveRepository.GetPendingLeavesForEmployee(employeeId);
            var approvedLeaves = await _employeeLeaveRepository.GetApprovedLeavesForEmployee(employeeId);
            var overlappingDates = leaveDates.Where(date =>
                pendingLeaves.Any(leave => leave.EmployeeLeaveDates.Any(ld => ld.Date == date && ld.EmployeeLeaveId != employeeLeave.Id) ||
                approvedLeaves.Any(leave => leave.EmployeeLeaveDates.Any(ld => ld.Date == date && ld.EmployeeLeaveId != employeeLeave.Id)))

            ).ToList();
            if (overlappingDates.Any())
            {
                errors.Add($"Some dates already have pending or approved leave: {string.Join(", ", overlappingDates)}.");
                return;
            }

            var workingDays = await CalculateWorkingDays(leaveDates);
            if (workingDays == 0)
            {
                errors.Add("Leave request cannot be for weekends only or for zero working days.");
                return;
            }
        }

        public async Task<EmployeeLeaveResponseDto?> EmployeeLeaveRequestDto(int leaveRequestId)
        {
            try
            {
                var employeeLeave = await (await _employeeLeaveRepository.FindByCondition(x => x.Id == leaveRequestId))
                .Include(l => l.LeaveType)
                .Include(l => l.EmployeeLeaveDates)
                .Include(l => l.Employee).ThenInclude(e => e.User)
                .Include(l => l.Employee).ThenInclude(e => e.Department)
                .Include(l => l.Employee).ThenInclude(e => e.Designation)
                .FirstOrDefaultAsync();

                if (employeeLeave == null)
                {
                    return null;
                }

                var leaveResponseDto = _mapper.Map<EmployeeLeaveResponseDto>(employeeLeave);

                var employee = employeeLeave.Employee;
                var user = employeeLeave.Employee.User;
                var leaveType = employeeLeave.LeaveType;

                if (employeeLeave.ApproverId != null)
                {
                    var approver = await (await _employeeRepository.FindByCondition(e => e.Id == employeeLeave.ApproverId))
                        .Include(e => e.User)
                        .FirstOrDefaultAsync();
                    leaveResponseDto.ApproverName = approver?.User.FullName;
                }

                leaveResponseDto.EmployeeName = user?.FullName;
                leaveResponseDto.LeaveTypeName = leaveType?.Name;
                leaveResponseDto.IsHalfDay = leaveResponseDto.HalfDayShift == null ? false : true;
                leaveResponseDto.HalfDayShiftName = leaveResponseDto.HalfDayShift == null ? null : Enum.GetName(typeof(HalfDayType), leaveResponseDto.HalfDayShift);
                leaveResponseDto.Department = employee.Department.DepartmentName;
                leaveResponseDto.Designation = employee.Designation.Type;

                var leaveLogs = await _employeeLeaveLogRepository.GetLogsForLeaveAsync(employeeLeave.Id);

                var leaveLogDtos = new List<EmployeeLeaveResponseLogDto>();

                foreach (var log in leaveLogs)
                {
                    var actionByUser = await (await _employeeRepository.FindByCondition(e => e.Id == log.ActionById))
                        .Include(e => e.User)
                        .FirstOrDefaultAsync();

                    leaveLogDtos.Add(new EmployeeLeaveResponseLogDto
                    {
                        Id = log.Id,
                        LeaveId = log.LeaveId,
                        ActionById = log.ActionById,
                        ActionByName = actionByUser?.User.FullName ?? " ",
                        LeaveStatus = log.LeaveStatus,
                        Remarks = log.Remarks,
                        CreatedOn = log.CreatedOn,
                    });
                }

                leaveResponseDto.EmployeeLeaveLogs = leaveLogDtos;
                return leaveResponseDto;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public async Task UpdateLeaveRequest(int leaveRequestId, string forwardedById, LeaveStatus targetStatus, string? remarks, List<string> errors, string redirectingUrl)
        {
            try
            {
                var leaveRequestLog = (await _employeeLeaveLogRepository.FindByCondition(x => x.LeaveId == leaveRequestId)).OrderByDescending(x => x.Id).FirstOrDefault();
                if (leaveRequestLog.LeaveStatus == LeaveStatus.Forwarded && targetStatus == LeaveStatus.Forwarded)
                {
                    errors.Add("The leave Request is already forwarded.");
                    return;
                }
                if (leaveRequestLog.LeaveStatus == LeaveStatus.Approved)
                {
                    errors.Add("The leave Request is already approved.");
                    return;

                }
                if (leaveRequestLog.LeaveStatus == LeaveStatus.Rejected)
                {
                    errors.Add("The leave Request is already rejected.");
                    return;
                }
                if (leaveRequestLog.LeaveStatus == LeaveStatus.Cancelled)
                {
                    errors.Add("The leave Request is already cancelled.");
                    return;
                }
                var employeeLeaveRequest = (await _employeeLeaveRepository.FindByCondition(l => l.Id == leaveRequestId)).Include(l => l.EmployeeLeaveDates).FirstOrDefault();
                var leaveDetails = (await _employeeLeaveRepository.FindByCondition(x => x.Id == leaveRequestId)).Include(x => x.LeaveType).FirstOrDefault();
                var forwardedBy = (await _employeeRepository.FindByCondition(e => e.UserId == forwardedById)).Include(e => e.User).FirstOrDefault();
                if (forwardedBy == null)
                {
                    errors.Add("Leave request not found.");
                    return;
                }
                if (employeeLeaveRequest.Status == LeaveStatus.Pending && targetStatus == LeaveStatus.Cancelled)
                {
                    employeeLeaveRequest.Status = targetStatus;
                    employeeLeaveRequest.UpdatedBy = forwardedBy.UserId;
                    employeeLeaveRequest.UpdatedOn = DateTimeOffset.Now;
                    await _employeeLeaveRepository.Update(employeeLeaveRequest);
                    await _employeeLeaveRepository.SaveChanges();
                    await _employeeLeaveLogRepository.Create(new EmployeeLeaveLog()
                    {
                        LeaveId = employeeLeaveRequest.Id,
                        LeaveStatus = targetStatus,
                        ActionById = forwardedBy!.Id,
                        Remarks = remarks ?? LeaveStatusStrings.GetLeaveStatusString(targetStatus)
                    });
                    await _employeeLeaveLogRepository.SaveChanges();
                    return;
                }
                var forwardedByRole = (await _userManager.GetRolesAsync(forwardedBy.User)).FirstOrDefault();
                if (forwardedByRole == null)
                {
                    errors.Add("User not found.");
                    return;
                }
                if (leaveDetails.TotalDays > 3)
                {
                    if (forwardedByRole == RoleHelper.Manager)
                    {
                        if (targetStatus == LeaveStatus.Forwarded)
                        {
                            await _employeeLeaveLogRepository.Create(new EmployeeLeaveLog()
                            {
                                LeaveId = employeeLeaveRequest.Id,
                                LeaveStatus = targetStatus,
                                ActionById = forwardedBy!.Id,
                                Remarks = remarks ?? LeaveStatusStrings.GetLeaveStatusString(targetStatus)
                            });
                            await _employeeLeaveLogRepository.SaveChanges();
                            employeeLeaveRequest.Status = targetStatus;
                            var employee = await (await _employeeRepository.FindByCondition(e => e.Id == employeeLeaveRequest.EmployeeId)).FirstOrDefaultAsync();
                            var user = await _userManager.FindByIdAsync(employee.UserId);
                            await _hubContext.Clients.User(user!.Id).SendAsync("ReceiveNotification", "Your leave request has received a response. Please check for updates.");
                            var notification = new Domain.Entities.Notifications()
                            {
                                Title = $"{LeaveStatusStrings.GetLeaveStatusString(targetStatus)}",
                                Message = $"Your {leaveDetails.LeaveType.Name} request has been {LeaveStatusStrings.GetLeaveStatusString(targetStatus)} to HR.",
                                UserId = user.Id,
                                NotificationType = NotificationType.Info,
                                Source = NotificationSource.LeaveRequest,
                                SourceId = employeeLeaveRequest.Id.ToString(),
                                RedirectionUrl = "",
                                CreatedBy = forwardedById
                            };
                            await _notificationRepository.Create(notification);
                            await _notificationRepository.SaveChanges();
                            var hrDetails = (await _userManager.GetUsersInRoleAsync("HR")).ToList();
                            var emails = new List<string>();
                            foreach (var hr in hrDetails)
                            {
                                emails.Add(hr.Email);

                            }
                            _ = Task.Run(async () => await SendLeaveRequestEmail(emails, leaveDetails, user.FullName, redirectingUrl, LeaveStatus.Forwarded));
                            return;
                        }
                        if (targetStatus == LeaveStatus.Rejected)
                        {
                            employeeLeaveRequest.Status = targetStatus;
                            employeeLeaveRequest.ApproverId = forwardedBy!.Id;
                            await _employeeLeaveRepository.Update(employeeLeaveRequest);
                            await _employeeLeaveRepository.SaveChanges();
                            await _employeeLeaveLogRepository.Create(new EmployeeLeaveLog()
                            {
                                LeaveId = employeeLeaveRequest.Id,
                                LeaveStatus = targetStatus,
                                ActionById = forwardedBy!.Id,
                                Remarks = remarks ?? LeaveStatusStrings.GetLeaveStatusString(targetStatus)
                            });
                            await _employeeLeaveLogRepository.SaveChanges();
                            var employee = await (await _employeeRepository.FindByCondition(e => e.Id == employeeLeaveRequest.EmployeeId)).FirstOrDefaultAsync();
                            var user = await _userManager.FindByIdAsync(employee.UserId);
                            await _hubContext.Clients.User(user!.Id).SendAsync("ReceiveNotification", "Your leave request has received a response. Please check for updates.");
                            var notification = new Domain.Entities.Notifications()
                            {
                                Title = $"{LeaveStatusStrings.GetLeaveStatusString(targetStatus)}",
                                Message = $"Your {leaveDetails.LeaveType.Name} request has been {LeaveStatusStrings.GetLeaveStatusString(targetStatus)}.",
                                UserId = user.Id,
                                NotificationType = NotificationType.Error,
                                Source = NotificationSource.LeaveRequest,
                                SourceId = employeeLeaveRequest.Id.ToString(),
                                RedirectionUrl = "",
                                CreatedBy = forwardedById
                            };
                            await _notificationRepository.Create(notification);
                            var notifications = (await _notificationRepository.FindByCondition(n => n.Source == NotificationSource.LeaveRequest && n.SourceId == employeeLeaveRequest.Id.ToString()));
                            var notificationResult = new List<Domain.Entities.Notifications>();
                            foreach (var data in notifications)
                            {
                                data.RedirectionUrl = "";
                                notificationResult.Add(data);
                            }
                            _notificationRepository.UpdateRange(notificationResult);
                            await _notificationRepository.SaveChanges();
                            _ = Task.Run(async () => await SendLeaveRequestEmail(new List<string> { user.Email }, leaveDetails, user.FullName, redirectingUrl));
                            return;
                        }
                        else
                        {
                            errors.Add("Manager can either forward the request to the HR or reject the request.");
                            return;
                        }
                    }
                    else if (forwardedByRole == RoleHelper.HR)
                    {
                        if (leaveRequestLog == null)
                        {
                            errors.Add("The leave request should be forwarded by the manager first.");
                            return;
                        }
                        var actionBy = (await _employeeRepository.FindByCondition(e => e.Id == leaveRequestLog.ActionById)).Include(e => e.User).FirstOrDefault();
                        var actionByRole = (await _userManager.GetRolesAsync(actionBy.User)).FirstOrDefault();
                        if (actionByRole == RoleHelper.Manager)
                        {
                            forwardedBy = await (await _employeeRepository.FindByCondition(e => e.UserId == forwardedById)).FirstOrDefaultAsync();
                            if (forwardedBy == null)
                            {
                                errors.Add("The total days for leave is more than 3 days so only the HR can approve it.");
                                return;
                            }
                            employeeLeaveRequest.Status = targetStatus;
                            employeeLeaveRequest.ApproverId = forwardedBy!.Id;
                            await _employeeLeaveRepository.Update(employeeLeaveRequest);
                            await _employeeLeaveRepository.SaveChanges();
                            var employee = await (await _employeeRepository.FindByCondition(e => e.Id == employeeLeaveRequest.EmployeeId)).FirstOrDefaultAsync();
                            var user = await _userManager.FindByIdAsync(employee.UserId);
                            await _hubContext.Clients.User(user!.Id).SendAsync("ReceiveNotification", "Your leave request has received a response. Please check for updates.");

                            await _employeeLeaveLogRepository.Create(new EmployeeLeaveLog()
                            {
                                LeaveId = employeeLeaveRequest.Id,
                                LeaveStatus = targetStatus,
                                ActionById = forwardedBy!.Id,
                                Remarks = remarks ?? LeaveStatusStrings.GetLeaveStatusString(targetStatus)
                            });

                            await _employeeLeaveLogRepository.SaveChanges();
                            if (targetStatus == LeaveStatus.Approved || targetStatus == LeaveStatus.Rejected)
                            {
                                var notifications = (await _notificationRepository.FindByCondition(n => n.Source == NotificationSource.LeaveRequest && n.SourceId == employeeLeaveRequest.Id.ToString()));
                                var notificationResult = new List<Domain.Entities.Notifications>();
                                foreach (var data in notifications)
                                {
                                    data.RedirectionUrl = "";
                                    notificationResult.Add(data);
                                }
                                _notificationRepository.UpdateRange(notificationResult);

                                var notification = new Domain.Entities.Notifications()
                                {
                                    Title = $"{LeaveStatusStrings.GetLeaveStatusString(targetStatus)}",
                                    Message = $"Your {leaveDetails.LeaveType.Name} request has been {LeaveStatusStrings.GetLeaveStatusString(targetStatus)}.",
                                    UserId = user.Id,
                                    NotificationType = NotificationType.Success,
                                    Source = NotificationSource.LeaveRequest,
                                    SourceId = employeeLeaveRequest.Id.ToString(),
                                    RedirectionUrl = "",
                                    CreatedBy = forwardedById
                                };
                                await _notificationRepository.Create(notification);
                                await _notificationRepository.SaveChanges();
                                _ = Task.Run(async () => await SendLeaveRequestEmail(new List<string> { user.Email }, leaveDetails, user.FullName, redirectingUrl, targetStatus));
                            }
                        }
                        else
                        {
                            errors.Add("The leave request should be forwarded by the manager.");
                            return;
                        }
                    }
                    else
                    {
                        errors.Add("Either HR or Manager can take action on this request.");
                        return;
                    }
                }
                else
                {
                    if (forwardedBy == null)
                    {
                        errors.Add("User not found.");
                        return;
                    }
                    if (targetStatus == LeaveStatus.Approved && employeeLeaveRequest.EmployeeId == forwardedBy.Id)
                    {
                        errors.Add("You cannot approve your own leave request.");
                        return;
                    }
                    if (targetStatus == LeaveStatus.Forwarded && employeeLeaveRequest.EmployeeId == forwardedBy.Id)
                    {
                        errors.Add("You cannot forward your own leave request.");
                        return;
                    }
                    if (targetStatus == LeaveStatus.Rejected && employeeLeaveRequest.EmployeeId == forwardedBy.Id)
                    {
                        errors.Add("You cannot reject your own leave request.");
                        return;
                    }
                    if (targetStatus == LeaveStatus.Cancelled && employeeLeaveRequest.EmployeeId != forwardedBy.Id)
                    {
                        errors.Add("You cannot cancel someone else's leave request.");
                        return;
                    }
                    if (employeeLeaveRequest == null)
                    {
                        errors.Add("Leave request not found.");
                        return;
                    }
                    if (employeeLeaveRequest.Status == LeaveStatus.Approved)
                    {
                        errors.Add("Leave request is already approved.");
                        return;
                    }
                    if (employeeLeaveRequest.Status == LeaveStatus.Rejected)
                    {
                        errors.Add("Leave request is already rejected.");
                        return;
                    }
                    if (employeeLeaveRequest.Status == LeaveStatus.Cancelled)
                    {
                        errors.Add("Leave request is already cancelled.");
                        return;
                    }
                    if (targetStatus == LeaveStatus.Pending)
                    {
                        errors.Add("Leave request cannot be set to pending.");
                        return;
                    }

                    employeeLeaveRequest.Status = targetStatus;
                    if (targetStatus == LeaveStatus.Approved || targetStatus == LeaveStatus.Rejected)
                    {
                        employeeLeaveRequest.ApproverId = forwardedBy!.Id;
                    }
                    await _employeeLeaveRepository.Update(employeeLeaveRequest);
                    await _employeeLeaveRepository.SaveChanges();
                    await _employeeLeaveLogRepository.Create(new EmployeeLeaveLog()
                    {
                        LeaveId = employeeLeaveRequest.Id,
                        LeaveStatus = targetStatus,
                        ActionById = forwardedBy!.Id,
                        Remarks = remarks ?? LeaveStatusStrings.GetLeaveStatusString(targetStatus)
                    });
                    await _employeeLeaveLogRepository.SaveChanges();
                    var employee = await _employeeRepository.GetById(employeeLeaveRequest.EmployeeId);
                    var user = await _userManager.FindByIdAsync(employee.UserId);
                    await _hubContext.Clients.User(user!.Id).SendAsync("ReceiveNotification", "Your leave request has received a response. Please check for updates.");
                    var notification = new Domain.Entities.Notifications()
                    {
                        Title = $"{LeaveStatusStrings.GetLeaveStatusString(targetStatus)}",
                        Message = $"Your {leaveDetails.LeaveType.Name} request has been {LeaveStatusStrings.GetLeaveStatusString(targetStatus)}.",
                        UserId = user.Id,
                        NotificationType = NotificationType.Success,
                        Source = NotificationSource.LeaveRequest,
                        SourceId = employeeLeaveRequest.Id.ToString(),
                        RedirectionUrl = "",
                        CreatedBy = forwardedById
                    };
                    await _notificationRepository.Create(notification);
                    if (targetStatus == LeaveStatus.Approved || targetStatus == LeaveStatus.Rejected)
                    {
                        var notifications = (await _notificationRepository.FindByCondition(n => n.Source == NotificationSource.LeaveRequest && n.SourceId == employeeLeaveRequest.Id.ToString()));
                        var notificationResult = new List<Domain.Entities.Notifications>();
                        foreach (var data in notifications)
                        {
                            data.RedirectionUrl = "";
                            notificationResult.Add(data);
                        }
                        _notificationRepository.UpdateRange(notificationResult);
                        _ = Task.Run(async () => await SendLeaveRequestEmail(new List<string> { user.Email }, leaveDetails, user.FullName, redirectingUrl, targetStatus));
                    }
                    await _notificationRepository.SaveChanges();
                }
                if (targetStatus == LeaveStatus.Approved)
                {
                    var leaveDates = employeeLeaveRequest.EmployeeLeaveDates.Select(ld => ld.Date).ToList();

                    var lunchOrders = (await _lunchOrderRepository
                        .FindByCondition(x =>
                            x.EmployeeId == employeeLeaveRequest.EmployeeId &&
                            leaveDates.Contains(x.Date))
                        ).ToList();
                    foreach (var lunchOrder in lunchOrders)
                    {
                        lunchOrder.LunchOrderType = LunchOrderType.NA;
                    }
                    _lunchOrderRepository.UpdateRange(lunchOrders);
                    await _lunchOrderRepository.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }
        }

        public async Task<EmployeeLeaveResponseDetailDto> GetEmployeeLeavesAsync(string filterQuery = null, LeaveStatus? leaveStatus = null, DateTime? specificDate = null, int pageSize = 10, int pageCount = 1)
        {
            return await _employeeLeaveRepository.GetEmployeeLeavesAsync(filterQuery, leaveStatus, specificDate, pageSize, pageCount);
        }

        public async Task<LeaveResponseEmployeeId> GetLeaveByEmployeeId(int Id, List<string> errors)
        {
            var employeeDetail = (await _employeeRepository.FindByCondition(x => x.Id == Id)).FirstOrDefault();
            if (employeeDetail != null)
            {
                var userDetail = await _userManager.FindByIdAsync(employeeDetail.UserId);
                if (userDetail == null)
                {
                    errors.Add($"User not found.");
                    return null;
                }
                var departmentDetail = (await _departmentRepository.FindByCondition(x => x.Id == employeeDetail.DepartmentId)).FirstOrDefault();
                if (departmentDetail == null)
                {
                    errors.Add($"Department not found.");
                    return null;
                }
                var designationDetail = (await _designationRepository.FindByCondition(x => x.Id == employeeDetail.DesignationId)).FirstOrDefault();
                if (designationDetail == null)
                {
                    errors.Add($"Designation not found.");
                    return null;
                }
                var fiscalYear = (await _fiscalYearRepository.FindByCondition(x => x.IsCurrent)).FirstOrDefault();
                if (fiscalYear == null)
                {
                    errors.Add($"Fiscal Year is null.");
                    return null;
                }
                var leave = (await _employeeLeaveRepository
                 .FindByCondition(x => x.EmployeeId == Id && x.Status == LeaveStatus.Approved))
                 .Include(x => x.EmployeeLeaveDates)
                 .SelectMany(x => x.EmployeeLeaveDates)
                 .Where(ld => ld.Date >= fiscalYear.StartDate && ld.Date <= fiscalYear.EndDate)
                 .Include(l => l.EmployeeLeave)
                 .ToList();
                var leaveTypes = (await _leaveTypeRepository.FindAll()).ToList();
                var leaveConfiguration = (await _leaveManagementRepository.FindByCondition(x => x.FiscalYearId == fiscalYear.Id)).ToList();
                if (leaveConfiguration.Count == 0)
                {
                    errors.Add($"Leave Days haven't been set for {fiscalYear.Name}.");
                    return null;
                }
                var leaveHistories = leaveTypes
                .Select(leaveType =>
                {
                    var config = leaveConfiguration.FirstOrDefault(lc => lc.LeaveTypeId == leaveType.Id);
                    return new LeaveHistory
                    {
                        LeaveTypeId = leaveType.Id,
                        LeaveTypeName = leaveType.Name,
                        allocatedLeaveDays = config?.DaysAllocated ?? 0,
                        TotalNumberOfLeavesTaken = 0,
                        remainingLeaveDays = config?.DaysAllocated ?? 0
                    };
                })
                .ToList();

                foreach (var group in leave.GroupBy(ld => ld.EmployeeLeave.LeaveTypeId))
                {
                    var leaveHistory = leaveHistories.FirstOrDefault(lh => lh.LeaveTypeId == group.Key);
                    if (leaveHistory != null)
                    {
                        leaveHistory.TotalNumberOfLeavesTaken = group.Sum(ld => ld.EmployeeLeave.HalfDayShift != null ? 0.5m : 1.0m);
                        leaveHistory.remainingLeaveDays = leaveHistory.allocatedLeaveDays - leaveHistory.TotalNumberOfLeavesTaken;
                    }
                }
                var leaveResponse = new LeaveResponseEmployeeId
                {
                    EmployeeName = userDetail.FullName,
                    Department = departmentDetail.DepartmentName,
                    Designation = designationDetail.Type,
                    FiscalYear = fiscalYear.Name,
                    leaveHistories = leaveHistories
                };

                return leaveResponse;
            }
            errors.Add("Employee not found.");
            return null;
        }

        public async Task<PagedList<EmployeeRequestHistoryDto>> GetEmployeeLeaveRequestHistoryAsync(List<string> errors, string userId, int pageSize = 10, int pageCount = 1)
        {
            var fiscalyYear = (await _fiscalYearRepository.FindByCondition(f => f.IsCurrent)).FirstOrDefault();
            if (fiscalyYear == null)
            {
                errors.Add("Current fiscal year has not been set.");
                return new PagedList<EmployeeRequestHistoryDto>();
            }
            var employee = await (await _employeeRepository.FindByCondition(e => e.UserId == userId)).FirstOrDefaultAsync();
            var employeeLeaveRequests = await (await _employeeLeaveRepository.FindByCondition(x => x.EmployeeId == employee.Id))
                .Include(x => x.LeaveType)
                .Include(x => x.Approver)
                .ThenInclude(x => x.User)
                .Include(x => x.EmployeeLeaveLogs)
                .Include(x => x.EmployeeLeaveDates)
                .Include(x => x.Employee)
                .ThenInclude(x => x.Department)
                .Include(x => x.Employee)
                .ThenInclude(x => x.Department)
                .Include(x => x.Employee)
                .ThenInclude(x => x.User)
                .Include(x => x.Employee)
                .ThenInclude(x => x.Designation)
                .Where(x => x.EmployeeLeaveDates.Any(ld => ld.Date >= fiscalyYear.StartDate && ld.Date <= fiscalyYear.EndDate))
                .OrderByDescending(x => x.CreatedOn)
                .ToListAsync();
            int count = employeeLeaveRequests.Count();
            employeeLeaveRequests.Skip((pageCount - 1) * pageSize)
                .Take(pageSize);
            List<EmployeeRequestHistoryDto> employeeRequestHistoryDtos = new List<EmployeeRequestHistoryDto>();
            foreach (var item in employeeLeaveRequests)
            {
                employeeRequestHistoryDtos.Add(
                    new EmployeeRequestHistoryDto()
                    {
                        CreatedOn = item.CreatedOn,
                        EmployeeId = item.EmployeeId,
                        FullName = item.Employee.User.FullName,
                        Id = item.Id,
                        LeaveStatus = item.Approver == null ? $"{item.Status.ToString()}" : item.Status == LeaveStatus.Cancelled ? $"{item.Status}" : $"{item.Status.ToString()} by {item.Approver.User.FullName}",
                        LeaveApprovalName = item.Approver == null ? "" : item.Approver.User.FullName,
                        LeaveCount = item.TotalDays,
                        LeaveReason = item.LeaveReason,
                        LeaveTypeName = item.LeaveType.Name,
                        UserId = item.Employee.User.Id,
                        Department = item.Employee.Department.DepartmentName,
                        Designation = item.Employee.Designation.Type,
                        Title = item.Subject,
                        HalfDayShift = item.HalfDayShift,
                        HalfDayShiftName = item.HalfDayShift == null ? null : Enum.GetName(typeof(HalfDayType), item.HalfDayShift)
                    });
            }
            return new PagedList<EmployeeRequestHistoryDto>
            {
                Items = employeeRequestHistoryDtos,
                CurrentPage = pageCount,
                PageSize = pageSize,
                TotalCount = count
            };

        }

        public async Task<string> CancelRequest(CancelLeaveRequestDTO dto, string loggedInUserId)
        {
            DateOnly dateOnly = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            var employee = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault() ?? throw new Exception("Employee not found.");
            var employeeLeaveDetail = (await _employeeLeaveRepository.FindByCondition(el => el.Id == dto.LeaveRequestId && el.EmployeeId == employee.Id)).Include(el => el.LeaveType).Include(el => el.EmployeeLeaveDates).FirstOrDefault() ?? throw new Exception("Leave request not found.");
            var approverDetails = (await _employeeRepository.FindByCondition(e => e.Id == employeeLeaveDetail.ApproverId)).Include(e => e.User).FirstOrDefault();
            if (approverDetails != null)
            {
                var approverRole = (await _userManager.GetRolesAsync(approverDetails.User)).FirstOrDefault();
            }
            if (employeeLeaveDetail.Status == LeaveStatus.Rejected)
            {
                throw new Exception("Rejected leave request cannot be cancelled.");
            }
            if (employeeLeaveDetail.Status == LeaveStatus.Cancelled)
            {
                throw new Exception("Leave request has already been cancelled.");
            }
            var employeeLeaveDates = (await _employeeLeaveDatesRepository.FindByCondition(eld => eld.EmployeeLeaveId == dto.LeaveRequestId && eld.EmployeeLeave.EmployeeId == employee.Id)).ToList() ?? throw new Exception("Leave dates not found.");
            var leaveStartDate = employeeLeaveDates.Select(x => x.Date).Min();
            if (dateOnly >= leaveStartDate)
            {
                throw new Exception("A leave request can be canceled anytime before the start date.");
            }
            using var transaction = _dbContext.Database.BeginTransaction();
            try
            {
                if (approverDetails != null)
                {
                    await SendEditedOrCancelledNotifications(approverDetails!.UserId, loggedInUserId, employeeLeaveDetail.Id, LeaveStatus.Cancelled, employeeLeaveDetail.Status, employee.User.FullName, employeeLeaveDetail.LeaveType.Name);
                    _ = Task.Run(async () => await SendLeaveRequestEmail(new List<string> { approverDetails.User.Email, employee.User.Email }, employeeLeaveDetail, employee.User.FullName, dto.RedirectingUrl, LeaveStatus.Cancelled));
                }
                var hrDetails = (await _userManager.GetUsersInRoleAsync("HR")).ToList();
                var hrIds = hrDetails.Select(x => x.Id).ToList();
                if (hrIds.Count() > 0)
                {
                    await _hubContext.Clients.Users(hrIds)
                                           .SendAsync("ReceiveNotification", "New Leave Request");
                }
                var managerDetails = (await _userManager.GetUsersInRoleAsync("Manager")).ToList();
                var managerIds = managerDetails.Select(m => m.Id).ToList();
                if (managerIds.Count() > 0)
                {
                    await _hubContext.Clients.Users(managerIds)
                                           .SendAsync("ReceiveNotification", "New Leave Request");
                }
                var emails = new List<string>();
                foreach (var hr in hrDetails)
                {
                    await SendEditedOrCancelledNotifications(hr.Id, loggedInUserId, employeeLeaveDetail.Id, LeaveStatus.Cancelled, employeeLeaveDetail.Status, employee.User.FullName, employeeLeaveDetail.LeaveType.Name);
                    emails.Add(hr.Email);
                }
                foreach (var manager in managerDetails)
                {
                    await SendEditedOrCancelledNotifications(manager.Id, loggedInUserId, employeeLeaveDetail.Id, LeaveStatus.Cancelled, employeeLeaveDetail.Status, employee.User.FullName, employeeLeaveDetail.LeaveType.Name);
                    emails.Add(manager.Email);
                }
                employeeLeaveDetail.Status = LeaveStatus.Cancelled;
                employeeLeaveDetail.UpdatedBy = loggedInUserId;
                employeeLeaveDetail.UpdatedOn = DateTimeOffset.Now;
                await _employeeLeaveRepository.Update(employeeLeaveDetail);
                await _employeeLeaveRepository.SaveChanges();
                var employeeLeaveLogDetail = new EmployeeLeaveLog()
                {
                    LeaveId = dto.LeaveRequestId,
                    LeaveStatus = LeaveStatus.Cancelled,
                    ActionById = employee.Id,
                    Remarks = dto.Remarks ?? LeaveStatusStrings.GetLeaveStatusString(LeaveStatus.Cancelled)
                };
                await _employeeLeaveLogRepository.Create(employeeLeaveLogDetail);
                await _employeeLeaveLogRepository.SaveChanges();

                emails.Add(employee.User.Email);
                _ = Task.Run(async () => await SendLeaveRequestEmail(emails, employeeLeaveDetail, employee.User.FullName, dto.RedirectingUrl, LeaveStatus.Cancelled));
                transaction.Commit();
                return ($"Leave request Id = {dto.LeaveRequestId} has been cancelled.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw ex;
            }
        }

        public async Task EditRequest(EditLeaveRequestDTO dto, string loggedInUserId, List<string> errors)
        {
            var hrDetail = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).FirstOrDefault();
            if (hrDetail == null)
            {
                errors.Add("HR not found.");
                return;
            }
            var leaveRequestDetail = (await _employeeLeaveRepository.FindByCondition(el => el.Id == dto.LeaveRequestId)).Include(el => el.LeaveType).FirstOrDefault();
            if (leaveRequestDetail == null)
            {
                errors.Add("Leave details not found.");
                return;
            }
            var approverDetail = (await _employeeRepository.FindByCondition(e => e.Id == leaveRequestDetail.ApproverId)).Include(e => e.User).FirstOrDefault();
            var approverRole = (await _userManager.GetRolesAsync(approverDetail.User)).FirstOrDefault();
            var employee = (await _employeeRepository.FindByCondition(e => e.Id == leaveRequestDetail.EmployeeId)).Include(e => e.User).FirstOrDefault();
            if (employee == null)
            {
                errors.Add("Employee not found.");
                return;
            }
            if (leaveRequestDetail.Status == LeaveStatus.Rejected || leaveRequestDetail.Status == LeaveStatus.Cancelled)
            {
                errors.Add("The leave request is either already rejected or cancelled.");
                return;
            }
            var currentFiscalYear = (await _fiscalYearRepository.FindByCondition(f => f.IsCurrent)).FirstOrDefault();
            if (currentFiscalYear == null)
            {
                errors.Add("Current fiscal year has not been set.");
                return;
            }
            await DaysValidation(dto.Dates, errors, employee.Id, leaveRequestDetail, currentFiscalYear);
            if (errors.Any())
            {
                return;
            }
            var leaveRequestDatesDetails = (await _employeeLeaveDatesRepository.FindByCondition(eld => eld.EmployeeLeaveId == leaveRequestDetail.Id)).ToList() ?? throw new Exception("Leave request dates not found.");
            _employeeLeaveDatesRepository.DeleteRange(leaveRequestDatesDetails);
            var leaveRequestDatesForAddition = new List<EmployeeLeaveDates>();
            foreach (var date in dto.Dates)
            {
                leaveRequestDatesForAddition.Add(new EmployeeLeaveDates
                {
                    EmployeeLeaveId = dto.LeaveRequestId,
                    Date = date,
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTimeOffset.Now
                });
            }
            _employeeLeaveDatesRepository.AddRange(leaveRequestDatesForAddition);
            await _employeeLeaveDatesRepository.SaveChanges();
            leaveRequestDetail.TotalDays = dto.Dates.Count();
            leaveRequestDetail.UpdatedBy = loggedInUserId;
            leaveRequestDetail.UpdatedOn = DateTimeOffset.Now;
            await _employeeLeaveRepository.Update(leaveRequestDetail);
            await _employeeLeaveRepository.SaveChanges();
            if (approverDetail != null)
            {
                await SendEditedOrCancelledNotifications(approverDetail!.UserId, loggedInUserId, leaveRequestDetail.Id, LeaveStatus.Edited, leaveRequestDetail.Status, employee.User.FullName, leaveRequestDetail.LeaveType.Name);
                await SendEditedOrCancelledNotifications(employee.UserId, loggedInUserId, leaveRequestDetail.Id, LeaveStatus.Edited, leaveRequestDetail.Status, employee.User.FullName, leaveRequestDetail.LeaveType.Name);
                _ = Task.Run(async () => await SendLeaveRequestEmail(new List<string> { approverDetail.User.Email, employee.User.Email }, leaveRequestDetail, employee.User.FullName, dto.RedirectingUrl, LeaveStatus.Edited));
                return;
            }
            await SendEditedOrCancelledNotifications(employee.UserId, loggedInUserId, leaveRequestDetail.Id, LeaveStatus.Edited, leaveRequestDetail.Status, employee.User.FullName, leaveRequestDetail.LeaveType.Name);
            _ = Task.Run(async () => await SendLeaveRequestEmail(new List<string> { employee.User.Email }, leaveRequestDetail, employee.User.FullName, dto.RedirectingUrl, LeaveStatus.Edited));
            return;
        }

        private async Task SendEditedOrCancelledNotifications(string userId, string loggedInUserId, int leaveRequestId, LeaveStatus leaveStatus, LeaveStatus status, string employeeName, string leaveType)
        {
            await _notificationRepository.Create(new Domain.Entities.Notifications()
            {
                Title = leaveStatus == LeaveStatus.Edited ? "Leave request edited." : "Leave request cancelled.",
                Message = leaveStatus == LeaveStatus.Edited ? $"{employeeName}'s {leaveType} has been edited." : $"{employeeName}'s {leaveType} has been cancelled.",
                UserId = userId,
                NotificationType = NotificationType.Success,
                Source = NotificationSource.LeaveRequest,
                SourceId = leaveRequestId.ToString(),
                RedirectionUrl = leaveStatus == LeaveStatus.Edited ? $"api/EmployeeLeaveRequest/{leaveRequestId}" : "",
                CreatedBy = loggedInUserId
            });
            await _notificationRepository.SaveChanges();
        }

        public async Task<List<LeaveSheetResponse>> GetLeaveSheet(DateOnly? FromDate, DateOnly? ToDate, string? SearchTerm, string loggedInUserId)
        {
            var fromDate = FromDate ?? DateOnly.FromDateTime(DateTimeOffset.Now.Date);
            var toDate = ToDate ?? (DateOnly.FromDateTime(DateTimeOffset.Now.Date)).AddDays(14);
            var employeeLeaveRequest = (await _employeeLeaveRepository.FindByCondition(el => el.Status == LeaveStatus.Approved))
                            .Include(el => el.Employee)
                                .ThenInclude(el => el.User)
                            .Include(el => el.Employee)
                                .ThenInclude(el => el.Department)
                            .Include(el => el.EmployeeLeaveDates)
                            .Include(e => e.LeaveType)
                            .AsEnumerable()
                            .Where(el => el.EmployeeLeaveDates.Any(eld => eld.Date >= fromDate && eld.Date <= toDate))
                            .OrderBy(el => el.Employee.User.FullName)
                            .ToList();
            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                employeeLeaveRequest = employeeLeaveRequest.Where(x => x.Employee.User.FullName.ToLower().Contains(SearchTerm.ToLower()) ||
                                        x.Employee.Department.DepartmentName.ToLower().Contains(SearchTerm.ToLower())).ToList();
            }
            var leaveSheetResponses = employeeLeaveRequest
                    .GroupBy(el => el.EmployeeId)
                    .Select(group => new LeaveSheetResponse
                    {
                        Name = group.FirstOrDefault()?.Employee?.User?.FullName,
                        Leaves = group.SelectMany(el => el.EmployeeLeaveDates)
                            .Where(eld => eld.Date >= fromDate && eld.Date <= toDate)
                            .GroupBy(el => el.EmployeeLeaveId)
                            .Select(g => new LeaveTypesAndDates
                            {
                                LeaveType = g.FirstOrDefault()?.EmployeeLeave.LeaveType.Name,
                                DatesAndDays = g.Select(eld => new DatesAndDays
                                {
                                    Date = eld.Date,
                                    Day = eld.Date.DayOfWeek.ToString()
                                })
                                .OrderBy(d => d.Date)
                                .ToList(),
                                HalfDay = g.FirstOrDefault()?.EmployeeLeave.HalfDayShift != null ? Enum.GetName(typeof(HalfDayType), g.FirstOrDefault()?.EmployeeLeave.HalfDayShift) : null, // Assuming same HalfDayType for grouped leave dates
                                Reason = group.FirstOrDefault()?.Employee.UserId == loggedInUserId ? g.FirstOrDefault()?.EmployeeLeave.LeaveReason : null
                            })
                            .ToList(),
                    })
                    .ToList();
            return leaveSheetResponses;
        }
    }
}


