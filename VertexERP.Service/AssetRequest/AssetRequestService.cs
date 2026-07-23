using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.AssetBalance;
using VertexERP.Service.EmailService;
using VertexERP.Service.InventoryAssign;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.SignalR;
using VertexERP.Service.EmployeeLeaveRequest;
using VertexERP.Service.RealTimeCommunication;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using System.Data;

namespace VertexERP.Service.AssetRequest
{
    public class AssetRequestService : IAssetRequestService
    {
        private readonly IAssetRequestRepository _assetRequestRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IAssetRequestLogRepository _assetRequestLogRepository;
        TimeZoneInfo nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
        private readonly IAssetBalanceService _assetBalanceService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly INotificationRepository _notificationRepository;
        private readonly EmailConfiguration _emailConfig;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDesignationRepository _designationRepository;

        public AssetRequestService(IAssetRequestRepository assetRequestRepository,
            IHttpContextProvider httpContextProvider,
            IAssetRequestLogRepository assetRequestLogRepository,
            IAssetRepository assetRepository,
            IAssetBalanceService assetBalanceService,
            IEmployeeRepository employeeRepository,
            IDesignationRepository designationRepository,
            IHubContext<RealTimeCommunicationHub> hubContext,
            UserManager<ApplicationUser> userManager, IEmailSender emailSender, IConfiguration configuration, INotificationRepository notificationRepository,
            EmailConfiguration emailConfig)
        {
            _assetRequestRepository = assetRequestRepository;
            _httpContextProvider = httpContextProvider;
            _assetRequestLogRepository = assetRequestLogRepository;
            _assetRepository = assetRepository;
            _assetBalanceService = assetBalanceService;
            _userManager = userManager;
            _emailSender = emailSender;
            _configuration = configuration;
            _hubContext = hubContext;
            _employeeRepository = employeeRepository;
            _notificationRepository = notificationRepository;
            _emailConfig = emailConfig;
            _designationRepository = designationRepository;
        }

        public async Task<PagedList<FilterAssetResponseDto>> FilterAllRequest(BaseFilter filter, string? userId = null, int? Status = null)
        {
            return await _assetRequestRepository.FilterMyRequest(filter, userId, Status);
        }

        public async Task<PagedList<FilterAssetResponseDto>> FilterMyRequest(BaseFilter filter, int? Status = null)
        {
            var userId = _httpContextProvider.GetCurrentUserId();
            return await _assetRequestRepository.FilterMyRequest(filter, userId, Status);
        }

        public async Task<AssetRequestPagedList<FilterAssetResponseDto>> FilterMyApprovals(BaseFilter filter, int? Status = null)
        {
            var user = await _userManager.FindByIdAsync(_httpContextProvider.GetCurrentUserId());
            var roles = await _userManager.GetRolesAsync(user);
            bool isManager = roles.Contains("Manager");
            return await _assetRequestRepository.FilterMyApprovals(filter, user.Id, isManager ,Status);
        }

        public async Task<Domain.Entities.AssetRequest> CreateAssetRequest(Domain.Entities.AssetRequest dto)
        {
            dto.CreatedBy = _httpContextProvider.GetCurrentUserId();
            dto.RequestedBy = _httpContextProvider.GetCurrentUserId();
            dto.RequestedQuantity = dto.Quantity;
            var createdByEmployee = await (await _employeeRepository.FindByCondition(x => x.UserId == dto.CreatedBy))
                .Include(q => q.Designation)
                .FirstOrDefaultAsync();
            if (createdByEmployee == null)
            {
                throw new ValidationException("User not found.");
            }
            if (dto.Approver == dto.RequestedBy)
            {
                throw new ValidationException("Requester and Approver user cannot be the same");
            }
            dto.RequestedOn = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone).Date);
            if (createdByEmployee.Designation.Type.ToLower() == "manager")
            {
                dto.Status = Domain.Enum.AssetRequestStatus.Forwarded;
            }
            await _assetRequestRepository.Create(dto);

            await _assetRequestRepository.SaveChanges();

            var assetRequestLog = new Domain.Entities.AssetRequestLog()
            {
                AssetRequestId = dto.Id,
                Requester = dto.RequestedBy,
                Approver = dto.Approver,
                Remarks = "New Request",
                Status = Domain.Enum.AssetRequestStatus.Pending,
                CreatedBy = dto.CreatedBy,
            };

            await _assetRequestLogRepository.Create(assetRequestLog);
            await _assetRequestLogRepository.SaveChanges();
            var user = await _userManager.FindByIdAsync(dto.RequestedBy);
            var approver = await _userManager.FindByIdAsync(dto.Approver);
            if (approver != null)
            {
                await _notificationRepository.Create(new Domain.Entities.Notifications()
                {
                    Title = "Asset Request",
                    Message = $"{user.FullName} has requested an asset and requires your approval.",
                    UserId = dto.Approver,
                    NotificationType = Domain.Enum.NotificationType.Alert,
                    Source = Domain.Enum.NotificationSource.AssetRequest,
                    SourceId = dto.Id.ToString(),
                    RedirectionUrl = $"api/AssetRequest/all-requests",
                    CreatedBy = user.Id
                });
                await _hubContext.Clients.User(dto.Approver)
                                     .SendAsync("ReceiveNotification", "You have a new asset request for approval");
            }
            await _notificationRepository.SaveChanges();
            

            return dto;
        }


        public async Task<Domain.Entities.AssetRequest> EditAssetRequest(EditAssetRequestDto dto, bool isAdminOrManager)
        {
            var assetRequest = await _assetRequestRepository.GetById(dto.Id);
            var userId = _httpContextProvider.GetCurrentUserId();
            var userDetails = await _userManager.FindByIdAsync(userId);
            var userRoles = await _userManager.GetRolesAsync(userDetails);
            if (assetRequest.CreatedBy != _httpContextProvider.GetCurrentUserId() && assetRequest.Approver != _httpContextProvider.GetCurrentUserId()
                && userRoles.FirstOrDefault().ToUpper() != "ADMIN" && userRoles.FirstOrDefault().ToUpper() != "HR")
            {
                throw new ValidationException("Only Original user can edit this request.");
            }

            assetRequest.UpdatedBy = _httpContextProvider.GetCurrentUserId();
            assetRequest.UpdatedOn = DateTime.Now;
            assetRequest.Remarks = dto.Remarks;
            assetRequest.Approver = assetRequest.Approver;
            assetRequest.Quantity = dto.Quantity;
            if (!isAdminOrManager)
            {
                assetRequest.RequestedQuantity = dto.Quantity;
            }

            await _assetRequestRepository.Update(assetRequest);
            await _assetRequestRepository.SaveChanges();

            var assetRequestLog = new Domain.Entities.AssetRequestLog()
            {
                AssetRequestId = dto.Id,
                Requester = _httpContextProvider.GetCurrentUserId(),
                Approver = assetRequest.Approver,
                Remarks = $"Edit Request New Asset:{assetRequest.AssetId} Quantity:{assetRequest.Quantity} and Approver is: {assetRequest.Approver}",
                Status = Domain.Enum.AssetRequestStatus.Pending,
                CreatedBy = assetRequest.CreatedBy,
            };

            await _assetRequestLogRepository.Create(assetRequestLog);
            await _assetRequestLogRepository.SaveChanges();

            return assetRequest;
        }


        public async Task CancelAssetRequest(int assetRequestId, string? remarks)
        {
            var assetRequest = await _assetRequestRepository.GetById(assetRequestId);
            if (assetRequest == null)
            {
                throw new ValidationException("Asset Request not found.");
            }

            if (assetRequest.RequestedBy != _httpContextProvider.GetCurrentUserId())
            {
                throw new ValidationException("User can only reject his/her asset requests.");
            }


            if (assetRequest.IsDeleted || assetRequest.Status == Domain.Enum.AssetRequestStatus.Declined)
            {
                throw new ValidationException("Asset request already cancelled.");
            }

            if ((assetRequest.Status == Domain.Enum.AssetRequestStatus.Approved))
            {
                throw new ValidationException("Asset request already approved, You can't cancel the request. Please revoke the inventory.");
            }


            assetRequest.IsDeleted = true;
            assetRequest.Status = Domain.Enum.AssetRequestStatus.Cancelled;
            await _assetRequestRepository.Update(assetRequest);
            await _assetRequestRepository.SaveChanges();

            var assetRequestLog = new Domain.Entities.AssetRequestLog()
            {
                AssetRequestId = assetRequestId,
                Requester = assetRequest.RequestedBy,
                Approver = assetRequest.Approver,
                Remarks = $"Request Cancel By User Remark:{remarks}",
                Status = Domain.Enum.AssetRequestStatus.Cancelled,
                CreatedBy = assetRequest.CreatedBy,
            };

            await _assetRequestLogRepository.Create(assetRequestLog);
            await _assetRequestLogRepository.SaveChanges();
        }

        public async Task RejectAssetRequest(int assetRequestId, string? remarks)
        {
            var assetRequest = await _assetRequestRepository.GetById(assetRequestId);
            if (assetRequest == null)
            {
                throw new ValidationException("Asset Request not found.");
            }

            if (assetRequest.Approver != _httpContextProvider.GetCurrentUserId())
            {
                throw new ValidationException("Only Approver can reject requests.");
            }

            if (assetRequest.IsDeleted || assetRequest.Status == Domain.Enum.AssetRequestStatus.Declined)
            {
                throw new ValidationException("Asset request already cancelled.");
            }

            if ((assetRequest.Status == Domain.Enum.AssetRequestStatus.Approved))
            {
                throw new ValidationException("Asset request already approved, You can't cancel the request. Please revoke the inventory.");
            }
            var asset = (await _assetRepository.FindByCondition(a => a.Id == assetRequest.AssetId)).FirstOrDefault() ?? throw new Exception("Asset not found");
            assetRequest.IsDeleted = false;
            assetRequest.Remarks = remarks;
            assetRequest.Status = Domain.Enum.AssetRequestStatus.Declined;
            assetRequest.ApprovalRemarks = remarks;
            assetRequest.ApprovedOn = DateOnly.FromDateTime(DateTime.Now);
            await _assetRequestRepository.Update(assetRequest);
            await _assetRequestRepository.SaveChanges();

            var assetRequestLog = new Domain.Entities.AssetRequestLog()
            {
                AssetRequestId = assetRequestId,
                Requester = assetRequest.RequestedBy,
                Approver = assetRequest.Approver,
                Remarks = $"Request Declined By Approver Remark:{remarks}",
                Status = Domain.Enum.AssetRequestStatus.Declined,
                CreatedBy = assetRequest.CreatedBy,
            };
            var approver = await _userManager.FindByIdAsync(assetRequest.Approver);
            await _notificationRepository.Create(new Domain.Entities.Notifications()
            {
                Title = "Asset Request",
                Message = $"Your asset request {asset?.Name} has been rejected.",
                UserId = assetRequest.RequestedBy,
                NotificationType = Domain.Enum.NotificationType.Error,
                Source = Domain.Enum.NotificationSource.AssetRequest,
                SourceId = assetRequest.Id.ToString(),
                RedirectionUrl = "",
                CreatedBy = approver.Id
            });
            await _hubContext.Clients.User(assetRequest.RequestedBy)
                                          .SendAsync("ReceiveNotification", "Asset Request Rejected");
            var notifications = await _notificationRepository.FindByCondition(n => n.Source == Domain.Enum.NotificationSource.AssetRequest && n.SourceId == assetRequest.Id.ToString());
            var notificationList = new List<Domain.Entities.Notifications>();
            foreach (var notification in notifications)
            {
                notification.RedirectionUrl = "";
                notification.UpdatedBy = approver.Id;
                notificationList.Add(notification);
            }
            _notificationRepository.UpdateRange(notificationList);
            await _notificationRepository.SaveChanges();
            await _assetRequestLogRepository.Create(assetRequestLog);
            await _assetRequestLogRepository.SaveChanges();
        }

        public async Task ApproveAssetRequest(int assetRequestId, string? remarks)
        {
            var assetRequest = await _assetRequestRepository.GetById(assetRequestId);
            if (assetRequest == null)
            {
                throw new ValidationException("Asset Request not found.");
            }
            var asset = (await _assetRepository.FindByCondition(a => a.Id == assetRequest.AssetId)).FirstOrDefault() ?? throw new Exception("Asset not found");
            var availableBalance = await _assetBalanceService.GetBalance(assetRequest.AssetId);
            if (assetRequest.Quantity > availableBalance.Balance)
            {
                throw new ValidationException($"Requested quantity ({assetRequest.Quantity}) exceeds the available balance ({availableBalance.Balance}). Please adjust the request.");
            }

            if (assetRequest.Approver != _httpContextProvider.GetCurrentUserId())
            {
                throw new ValidationException("Only Approver can approve requests.");
            }

            if (assetRequest.IsDeleted || assetRequest.Status == Domain.Enum.AssetRequestStatus.Declined)
            {
                throw new ValidationException("Asset request already cancelled.");
            }

            if ((assetRequest.Status == Domain.Enum.AssetRequestStatus.Approved))
            {
                throw new ValidationException("Asset request already approved, You can't approve the request.");
            }
            if (assetRequest.Status == Domain.Enum.AssetRequestStatus.Pending)
            {
                throw new ValidationException("Asset request must be forwarded first.");
            }
            assetRequest.IsDeleted = false;
            assetRequest.Status = Domain.Enum.AssetRequestStatus.Approved;
            assetRequest.ApprovalRemarks = remarks;
            assetRequest.ApprovedOn = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone).Date);
            await _assetRequestRepository.Update(assetRequest);
            await _assetRequestRepository.SaveChanges();

            var assetRequestLog = new Domain.Entities.AssetRequestLog()
            {
                AssetRequestId = assetRequestId,
                Requester = assetRequest.RequestedBy,
                Approver = assetRequest.Approver,
                Remarks = $"Request Approved By Approver Remark:{remarks}",
                Status = Domain.Enum.AssetRequestStatus.Approved,
                CreatedBy = assetRequest.CreatedBy,
            };

            await _assetRequestLogRepository.Create(assetRequestLog);
            await _assetRequestLogRepository.SaveChanges();
            var approver = await _userManager.FindByIdAsync(assetRequest.Approver);
            await _notificationRepository.Create(new Domain.Entities.Notifications()
            {
                Title = "Asset Request",
                Message = $"Your asset request for {asset.Name} has been approved.",
                UserId = assetRequest.RequestedBy,
                NotificationType = Domain.Enum.NotificationType.Success,
                Source = Domain.Enum.NotificationSource.AssetRequest,
                SourceId = assetRequest.Id.ToString(),
                RedirectionUrl = "",
                CreatedBy = approver.Id
            });
            await _hubContext.Clients.User(assetRequest.RequestedBy)
                                          .SendAsync("ReceiveNotification", "Asset Request Approved");
            var notifications = await _notificationRepository.FindByCondition(n => n.Source == Domain.Enum.NotificationSource.AssetRequest && n.SourceId == assetRequest.Id.ToString());
            var notificationList = new List<Domain.Entities.Notifications>();
            foreach (var notification in notifications)
            {
                notification.RedirectionUrl = "";
                notification.UpdatedBy = approver.Id;
                notificationList.Add(notification);
            }
            _notificationRepository.UpdateRange(notificationList);
            await _notificationRepository.SaveChanges();
        }

        public async Task ForwardAssetRequest(int assetRequestId, string newApprover, string? remarks)
        {
            var assetRequest = await _assetRequestRepository.GetById(assetRequestId);
            var asset = (await _assetRepository.FindByCondition(a => a.Id == assetRequest.AssetId)).FirstOrDefault() ?? throw new Exception("Asset not found");
            if (assetRequest == null)
            {
                throw new ValidationException("Asset Request not found.");
            }

            if (assetRequest.Approver == newApprover)
            {
                throw new ValidationException("Target Approver can't be same.");
            }

            if (assetRequest.Approver != _httpContextProvider.GetCurrentUserId())
            {
                throw new ValidationException("Only Approver can forward requests.");
            }

            if (assetRequest.IsDeleted || assetRequest.Status == Domain.Enum.AssetRequestStatus.Declined)
            {
                throw new ValidationException("Asset request already cancelled.");
            }

            if ((assetRequest.Status == Domain.Enum.AssetRequestStatus.Approved))
            {
                throw new ValidationException("Asset request already approved, You can't cancel the request. Please revoke the inventory.");
            }
            if (assetRequest.Approver == assetRequest.RequestedBy)
            {
                throw new ValidationException("Requester and Approver user can not be same");
            }
            var assetRequestLog = new Domain.Entities.AssetRequestLog()
            {
                AssetRequestId = assetRequestId,
                Requester = assetRequest.RequestedBy,
                Approver = assetRequest.Approver,
                Remarks = $"Request Forwarded By Approver:{assetRequest.Approver} New Approver:{newApprover} Approver Remarks:{remarks}",
                Status = Domain.Enum.AssetRequestStatus.Forwarded,
                CreatedBy = assetRequest.CreatedBy,
            };

            assetRequest.IsDeleted = false;
            assetRequest.Status = Domain.Enum.AssetRequestStatus.Forwarded;
            assetRequest.Approver = newApprover;
            assetRequest.Remarks = string.IsNullOrWhiteSpace(remarks) ? assetRequest.Remarks : remarks;
            await _assetRequestRepository.Update(assetRequest);
            await _assetRequestRepository.SaveChanges();

            await _assetRequestLogRepository.Create(assetRequestLog);
            await _assetRequestLogRepository.SaveChanges();
            var approver = await _userManager.FindByIdAsync(assetRequest.Approver);
            await _notificationRepository.Create(new Domain.Entities.Notifications()
            {
                Title = "Asset Request",
                Message = $"Your asset request for {asset.Name} has been forwarded to HR.",
                UserId = assetRequest.RequestedBy,
                NotificationType = Domain.Enum.NotificationType.Info,
                Source = Domain.Enum.NotificationSource.AssetRequest,
                SourceId = assetRequest.Id.ToString(),
                RedirectionUrl = "",
                CreatedBy = approver.Id
            });
            await _notificationRepository.Create(new Domain.Entities.Notifications()
            {
                Title = "Asset Request",
                Message = $"You have a new asset request",
                UserId = newApprover,
                NotificationType = Domain.Enum.NotificationType.Info,
                Source = Domain.Enum.NotificationSource.AssetRequest,
                SourceId = assetRequest.Id.ToString(),
                RedirectionUrl = $"api/AssetRequest/all-requests",
                CreatedBy = approver.Id
            });
            await _hubContext.Clients.User(assetRequest.RequestedBy)
                                          .SendAsync("ReceiveNotification", "Asset Request Forwarded!");
            await _hubContext.Clients.User(newApprover)
                              .SendAsync("ReceiveNotification", "New Asset Request!");
            await _notificationRepository.SaveChanges();
        }

        public async Task<PagedList<FilterAssetResponseDto>> UserWiseInventoryAssignmentReport(BaseFilter filter, string? userId = null, int? Status = null)
        {
            return await _assetRequestRepository.FilterMyRequest(filter, userId, Status);
        }

        public async Task<Domain.Entities.AssetRequest> InventoryAssign(InventoryAssignDto dto)
        {
            var asset = await _assetRepository.GetById(dto.AssetId);
            var availableBalance = await _assetBalanceService.GetBalance(dto.AssetId);
            if (dto.Quantity > availableBalance.Balance)
            {
                throw new ValidationException($"Only {availableBalance.Balance} Quantity is available.");
            }
            var loggedinUser = _httpContextProvider.GetCurrentUserId();
            if (dto.UserId == loggedinUser)
            {
                throw new ValidationException("Asset cannot be assigned to the assignee");
            }
            var assetRequest = new Domain.Entities.AssetRequest()
            {
                AssetId = dto.AssetId,
                Asset = asset,
                RequestedBy = dto.UserId,
                RequestedOn = DateOnly.Parse(dto.RequestedOn),
                Quantity = dto.Quantity,
                Remarks = dto.Remarks,
                Status = Domain.Enum.AssetRequestStatus.Approved,
                Approver = _httpContextProvider.GetCurrentUserId(),
                ApprovedOn = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone).Date),
                ApprovalRemarks = dto.Remarks,
                CreatedBy = _httpContextProvider.GetCurrentUserId(),
                RequestedQuantity = dto.Quantity
            };
            await _assetRequestRepository.Create(assetRequest);
            await _assetRequestRepository.SaveChanges();


            var assetRequestLog = new Domain.Entities.AssetRequestLog()
            {
                AssetRequestId = assetRequest.Id,
                Requester = assetRequest.RequestedBy,
                Approver = assetRequest.Approver,
                Remarks = "Inventory directly assign to user.",
                CreatedBy = assetRequest.CreatedBy,
            };
            await _assetRequestLogRepository.Create(assetRequestLog);
            await _assetRequestLogRepository.SaveChanges();
            var currentUserDetails = _userManager.Users.FirstOrDefault(x => x.Id == _httpContextProvider.GetCurrentUserId());
            var assignedUser = _userManager.Users.FirstOrDefault(x => x.Id == dto.UserId);
            var assignedUserSupervisor = _userManager.Users.FirstOrDefault(x => x.Id == assignedUser.ManagerId);
            _ = Task.Run(() => SendAssetRequestAssginedUser(assignedUser.FullName, assignedUser.Email, asset.Name, asset.Quantity, dto.Remarks, currentUserDetails.FullName, currentUserDetails.Designation));
            _ = Task.Run(() => SendAssetRequestAssginedUserManagerEmail(assignedUser.FullName, assignedUserSupervisor.Email, asset.Name, asset.Quantity, dto.Remarks, currentUserDetails.FullName, assignedUserSupervisor.FullName));
            return assetRequest;
        }

        public async Task ReturnAsset(int assetRequestId, string? remarks)
        {
            var assetRequest = await _assetRequestRepository.GetById(assetRequestId);
            if (assetRequest == null)
            {
                throw new ValidationException("Asset Request not found.");
            }

            if (assetRequest.IsDeleted || assetRequest.Status == Domain.Enum.AssetRequestStatus.Declined)
            {
                throw new ValidationException("Asset request already cancelled.");
            }

            assetRequest.IsDeleted = true;
            assetRequest.Status = Domain.Enum.AssetRequestStatus.Returned;
            await _assetRequestRepository.Update(assetRequest);
            await _assetRequestRepository.SaveChanges();

            var assetRequestLog = new Domain.Entities.AssetRequestLog()
            {
                AssetRequestId = assetRequestId,
                Requester = assetRequest.RequestedBy,
                Approver = assetRequest.Approver,
                Remarks = $"Asset Returned initiated by Admin, Remarks:{remarks}",
                Status = Domain.Enum.AssetRequestStatus.Returned,
                CreatedBy = assetRequest.CreatedBy,
            };

            await _assetRequestLogRepository.Create(assetRequestLog);
            await _assetRequestLogRepository.SaveChanges();
        }

        public async Task<AssetResponseDto> GetRequestAssetById(int assetRequestId)
        {
            var result = await _assetRequestRepository.GetById(assetRequestId);
            var dataMap = new AssetResponseDto()
            {
                Id = result.Id,
                RequestedBy = result.RequestedBy,
            };
            return dataMap;
        }
        private async Task SendAssetRequestAssginedUser(string user, string email, string assetName, decimal quantity, string remarks, string manager, string managerDesignation)
        {
            var subject = "Asset Assignment Notification";
            var body = $@"
            <html>
            <body>
                <p>Dear {user},</p>
                <p>This is to inform you that the following asset has been assigned to you:</p>
                <p><b>Product Name:</b> {assetName}</p>
                <p><b>Quantity:</b> {quantity}</p>
                <p><b>Remarks:</b> {remarks}</p>
                <p><a href='{_configuration["EmailSettings:FrontEndApplicationUrl"]}'>Click here to login</a></p>
                <p>Thank you.</p>
            <p>Best Regards</p>
            <p>{manager}</p>
            <p>{managerDesignation}</p>
            <p>Cricket Association of Nepal (CAN)</p>
            </body>
            </html>";
            var message = new Message(new List<string> { email }, subject, body, null);
            _ = Task.Run(() => _emailSender.SendEmailAsync(message));
        }
        private async Task SendAssetRequestAssginedUserManagerEmail(string user, string supervisorEmail, string assetName, decimal quantity, string remarks, string manager, string supervisor)
        {
            var subject = "Asset Assignment";
            var body = $@"
            <html>
            <body>
            <p>Dear {supervisor},</p>
            <p>This is to inform you that the following asset has been assigned to {user} by {manager}:</p>
            <p><b>Product Name:</b> {assetName}</p>
            <p><b>Quantity:</b> {quantity}</p>
            <p><b>Remarks:</b> {remarks}</p>
            <p><a href='{_configuration["EmailSettings:FrontEndApplicationUrl"]}'>Click here to login</a></p>
            <p>Thank you.</p>
            </body>
            </html>";
            var message = new Message(new List<string> { supervisorEmail }, subject, body, null);
            _ = Task.Run(() => _emailSender.SendEmailAsync(message));
        }
        public async Task<AssetRequestDetailDto> GetRequestDetailById(int assetRequestId, List<string> errors)
        {
            var assetRequest = (await _assetRequestRepository.FindByCondition(a => a.Id == assetRequestId))
                .Include(x => x.Asset)
                .FirstOrDefault()
                ;
            if (assetRequest == null)
            {
                errors.Add("Asset Request not found.");
                return null;
            }
            var requestedByEmployee = (await _employeeRepository.FindByCondition(x => x.UserId == assetRequest.RequestedBy))
                .Include(_employeeRepository => _employeeRepository.Department)
                .Include(_employeeRepository => _employeeRepository.Designation)
                .Include(_employeeRepository => _employeeRepository.User)
                .FirstOrDefault();
            if (assetRequest == null)
            {
                errors.Add("User not found.");
                return null;
            }
            var dataMap = new AssetRequestDetailDto()
            {
                Id = assetRequest.Id,
                FullName = requestedByEmployee.User.FullName,
                AssetTypeName = assetRequest.Asset.Type.ToString(),
                AssetName = assetRequest.Asset.Name,
                AssetType = assetRequest.Asset.Type,
                Quantity = assetRequest.Quantity,
                ApproverRemarks = assetRequest.ApprovalRemarks,
                Designation = requestedByEmployee.Designation.Type,
                Department = requestedByEmployee.Department.DepartmentName,
                RequestedDate = assetRequest.RequestedOn,
                Remarks = assetRequest.Remarks,
                Status = assetRequest.Status,
                StatusName = assetRequest.Status.DisplayString(),
                UnitTypeName = assetRequest.Asset.UnitType.ToString(),
            };
            return dataMap;
        }

        public async Task AssignAsset(AssignAssetDto dto, List<string> errors)
        {
            var employee = (await _employeeRepository.FindByCondition(x=> x.Id == dto.EmployeeId)).Include(e=> e.User)
                .FirstOrDefault();
            if(employee == null)
            {
                errors.Add("Employee not found.");
                return;
            }
            var asset = (await _assetRepository.FindByCondition(x => x.Id == dto.AssetId))
                .FirstOrDefault();  
            if (asset == null)
            {
                errors.Add("Asset not found.");
                return;
            }
            var availableBalance = await _assetBalanceService.GetBalance(dto.AssetId);
            if (dto.Quantity > availableBalance.Balance)
            {
                errors.Add($"Only {availableBalance.Balance} Quantity is available.");
                return;
            }
            var assetRequest = new Domain.Entities.AssetRequest()
            {
                AssetId = dto.AssetId,
                RequestedBy = employee.UserId,
                RequestedOn = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone).Date),
                Quantity = dto.Quantity,
                Remarks = dto.Remarks,
                Status = Domain.Enum.AssetRequestStatus.Approved,
                Approver = _httpContextProvider.GetCurrentUserId(),
                ApprovedOn = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, nepalTimeZone).Date),
                ApprovalRemarks = dto.Remarks,
                CreatedBy = _httpContextProvider.GetCurrentUserId(),
                RequestedQuantity = dto.Quantity
            };
            await _assetRequestRepository.Create(assetRequest);
            await _assetRequestRepository.SaveChanges();
            var assetRequestLog = new Domain.Entities.AssetRequestLog()
            {

                Approver = _httpContextProvider.GetCurrentUserId(),
                AssetRequestId = assetRequest.Id,
                CreatedBy = _httpContextProvider.GetCurrentUserId(),
                Remarks = dto.Remarks ?? "Asset Assigned",
                Requester = employee.UserId,
                Status = Domain.Enum.AssetRequestStatus.Approved,
            };
            await _assetRequestLogRepository.Create(assetRequestLog);
            await _assetRequestLogRepository.SaveChanges();

            await _notificationRepository.Create(new Domain.Entities.Notifications()
            {
                Title = "Asset Assigned",
                Message = $"HR as assigned you an Asset",
                UserId = employee.User.Id,
                NotificationType = Domain.Enum.NotificationType.Alert,
                Source = Domain.Enum.NotificationSource.AssetRequest,
                SourceId = assetRequest.Id.ToString(),
                RedirectionUrl = $"api/AssetRequest/all-requests",
                CreatedBy = _httpContextProvider.GetCurrentUserId()
            });
            await _hubContext.Clients.User(employee.User.Id)
                                 .SendAsync("ReceiveNotification", "You have a new asset assigned to you");
            await _notificationRepository.SaveChanges();
        }
    }
}
