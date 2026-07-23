using Amazon.S3.Model.Internal.MarshallTransformations;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.RealTimeCommunication;

namespace VertexERP.Service.AssetReturn
{
    public class AssetReturnService : IAssetReturnService
    {
        private readonly IAssetReturnRepository _assetReturnRepository;
        private readonly IMapper _mapper;
        private readonly IAssetRepository _assetRepository;
        private readonly IAssetRequestRepository _assetRequestRepository;
        private readonly IAssetRequestLogRepository _assetRequestLogRepository;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly INotificationRepository _notificationRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public AssetReturnService(IAssetReturnRepository assetReturnRepository,IMapper mapper, IAssetRepository assetRepository, IAssetRequestRepository assetRequestRepository, IAssetRequestLogRepository assetRequestLogRepository, IHttpContextProvider httpContextProvider, IHubContext<RealTimeCommunicationHub> hubContext, INotificationRepository notificationRepository, UserManager<ApplicationUser> userManager)
        {
            this._assetReturnRepository = assetReturnRepository;
            this._mapper = mapper;
            this._assetRepository = assetRepository;
            this._assetRequestRepository = assetRequestRepository;
            this._assetRequestLogRepository = assetRequestLogRepository;
            _httpContextProvider = httpContextProvider;
            _hubContext = hubContext;
            _notificationRepository = notificationRepository;
            _userManager = userManager;
        }

        public async Task RequestAssetReturn(AssetReturnRequestDto dto, List<string> errors)
        {
            var assetRequest = (await _assetRequestRepository.FindByCondition(x => x.Id == dto.AssetRequestId))
                .Include(x=> x.Asset)
                .FirstOrDefault();
            if (assetRequest == null || assetRequest.IsDeleted == true)
            {
                errors.Add("Asset Request not found");
                return;
            }
            if(assetRequest.Status == AssetRequestStatus.Returned)
            {
                errors.Add("Asset Request is already returned");
                return;
            }
            if(assetRequest.Status != AssetRequestStatus.Approved)
            {
                errors.Add("The asset request should be approved first");
                return;
            }
            if(assetRequest.Asset.Type == AssetType.Consumable)
            {
                errors.Add("Consumable Assets cannot be returned");
                return;
            }
            var assetReturnDomain = await _assetReturnRepository.FindByCondition(x => x.AssetRequestId == dto.AssetRequestId && x.Status == AssetReturnStatus.Pending);
            if(assetRequest != null && assetReturnDomain.Count() > 0)
            {
                errors.Add("The same asset return request is already pending");
                return;
            }
            if(assetRequest.Quantity < dto.Quantity)
            {
                errors.Add("Quantity should be less than or equal to requested quantity");
                return;
            }
            var assetReturn =  _mapper.Map<Domain.Entities.AssetReturn>(dto);
            assetReturn.Status = AssetReturnStatus.Pending;
            await _assetReturnRepository.Create(assetReturn);
            await _assetReturnRepository.SaveChanges();
            var hrDetails = (await _userManager.GetUsersInRoleAsync("HR")).ToList();
            var hrIds = hrDetails.Select(x => x.Id).ToList();
            if (hrIds.Count() > 0)
            {
                await _hubContext.Clients.Users(hrIds)
                                       .SendAsync("ReceiveNotification", "New Leave Request");
            }
            var user = await _userManager.FindByIdAsync(assetRequest.RequestedBy);
            foreach (var item in hrIds)
            {
                var notification = new Domain.Entities.Notifications
                {

                    Title = "Asset Return Request",
                    Message = $"Asset Return Request for {assetRequest.Asset.Name} has been requested by {user.FullName}",
                    CreatedBy = _httpContextProvider.GetCurrentUserId(),
                    UserId = item,
                    CreatedOn = DateTime.Now,
                    NotificationType = NotificationType.Alert,
                    Source = Domain.Enum.NotificationSource.AssetReturn,
                    SourceId = assetReturn.Id.ToString(),
                };
                await _notificationRepository.Create(notification);
                await _notificationRepository.SaveChanges();
            }
            
        }

        public async Task<List<AssetReturnDetailResponseDto>> RequestAssetReturnDetail(int assetRequestId, List<string> errors)
        {
                var assetReturnDomain = (await _assetReturnRepository
                    .FindByCondition(x => x.AssetRequestId == assetRequestId))
                    .Include(x => x.AssetRequest)
                        .ThenInclude(ar => ar.Asset)
                    .ToList();
                var assetReturnDto = _mapper.Map<List<AssetReturnDetailResponseDto>>(assetReturnDomain);
                for (int i = 0; i < assetReturnDto.Count(); i++)
                {
                    
                    assetReturnDto[i].AssetName = assetReturnDomain[i].AssetRequest.Asset.Name;
                    assetReturnDto[i].AssetDescription = assetReturnDomain[i].AssetRequest.Asset.Description;
                    assetReturnDto[i].AssetType = assetReturnDomain[i].AssetRequest.Asset.Type.ToString();
                    assetReturnDto[i].AssetUnitType = assetReturnDomain[i].AssetRequest.Asset.UnitType.ToString();
                  
                }
            return assetReturnDto;
        }


        public async Task ApproveAssetReturn(AssetReturnApproveDto dto, List<string> errors)
        {
            var assetReturn = (await _assetReturnRepository.FindByCondition(x => x.Id == dto.AssetReturnId))
                .Include(x=> x.AssetRequest)
                .ThenInclude(x=> x.Asset)
                .FirstOrDefault();
           
            if (assetReturn == null)
            {
                errors.Add("Asset Request not found");
                return;
            }
            if (assetReturn.Status == AssetReturnStatus.Returned)
            {
                errors.Add("Asset Return is already approved");
                return;
            }
            if (assetReturn.Status != AssetReturnStatus.Pending)
            {
                errors.Add("Asset Return is already approved or has been rejected.");
                return;
            }
            var assetRequest = assetReturn.AssetRequest;
            if(assetRequest.Status == AssetRequestStatus.Returned)
            {
                errors.Add("All the assets of this type was already returned");
                return;
            }
            if(dto.UpdateStatus == AssetReturnStatus.Returned)
            {
                assetReturn.Status = AssetReturnStatus.Returned;
                assetReturn.ApprovedBy = _httpContextProvider.GetCurrentUserId();
                assetRequest.Quantity = assetRequest.Quantity - assetReturn.Quantity;
                if (assetRequest.Quantity == 0)
                {
                    assetRequest.Status = AssetRequestStatus.Returned;
                    var assetRequestLog = new Domain.Entities.AssetRequestLog
                    {
                        AssetRequestId = assetRequest.Id,
                        Status = AssetRequestStatus.Returned,
                        Remarks = "Asset Returned",
                        CreatedBy = _httpContextProvider.GetCurrentUserId(),
                        Approver = _httpContextProvider.GetCurrentUserId(),
                        Requester = assetRequest.RequestedBy,
                    };
                    await _assetRequestLogRepository.Create(assetRequestLog);
                    await _assetRequestLogRepository.SaveChanges();
                }
                await _assetRequestRepository.Update(assetRequest);
                await _assetReturnRepository.Update(assetReturn);
                await _assetRequestRepository.SaveChanges();
                await _assetReturnRepository.SaveChanges();

                await _hubContext.Clients.User(assetReturn.AssetRequest.RequestedBy)
                                           .SendAsync("ReceiveNotification", "Asset Return Approved");
            
                var notification = new Domain.Entities.Notifications
                {
                        Title = "Asset Return Request Approved",
                        Message = $"Asset Return Request approved for {assetRequest.Asset.Name}",
                        CreatedBy = _httpContextProvider.GetCurrentUserId(),
                        UserId = assetReturn.AssetRequest.RequestedBy,
                        CreatedOn = DateTime.Now,
                        NotificationType = NotificationType.Alert,
                        Source = Domain.Enum.NotificationSource.AssetReturn,
                        SourceId = assetReturn.Id.ToString(),
                };
                await _notificationRepository.Create(notification);
                await _notificationRepository.SaveChanges();
            }
            else
            {
                assetReturn.Status = AssetReturnStatus.Rejected;
                assetReturn.ApprovedBy = _httpContextProvider.GetCurrentUserId();
                await _assetReturnRepository.Update(assetReturn);
                await _assetReturnRepository.SaveChanges();
                await _hubContext.Clients.User(assetReturn.AssetRequest.RequestedBy)
                           .SendAsync("ReceiveNotification", "Asset Return Approved");
                var notification = new Domain.Entities.Notifications
                {
                    Title = "Asset Return Request Rejected",
                    Message = $"Asset Return Request rejected for {assetRequest.Asset.Name}",
                    CreatedBy = _httpContextProvider.GetCurrentUserId(),
                    UserId = assetReturn.AssetRequest.RequestedBy,
                    CreatedOn = DateTime.Now,
                    NotificationType = NotificationType.Error,
                    Source = Domain.Enum.NotificationSource.AssetReturn,
                    SourceId = assetReturn.Id.ToString(),
                };
                await _notificationRepository.Create(notification);
                await _notificationRepository.SaveChanges();
            }

        }

        public Task<PagedList<AssetReturnResponse>> GetPendingAssetReturnRequests(string? userId, int? pageNumber = 1, int? pageSize = 10)
        {
            return _assetReturnRepository.GetPendingAssetReturnRequests(userId,pageNumber, pageSize);
        }
    }
}
