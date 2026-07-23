using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.PhysicalVerfication
{
    public class PhysicalVerificationService : IPhysicalVerificationService
    {
        private readonly IPhysicalVerificationRepository _physicalVerificationRepository;
        private readonly IAssetRequestRepository _assetRequestRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IHttpContextProvider _httpContextProvider;

        public PhysicalVerificationService(IPhysicalVerificationRepository physicalVerificationRepository,
            IAssetRequestRepository assetRequestRepository,
            IHttpContextProvider httpContextProvider,
            IAssetRepository assetRepository)
        {
            _physicalVerificationRepository = physicalVerificationRepository;
            _assetRequestRepository = assetRequestRepository;
            _httpContextProvider = httpContextProvider;
            _assetRepository = assetRepository;
        }

        public async Task<AssetPhysicalVerification> Verify(PhysicalVerificationRequestDto dto)
        {
            try
            {
                _ = DateOnly.Parse(dto.VerifiedOn);
            }
            catch (Exception ex)
            {
                throw new ValidationException("Invalid Verified date, Required Format is: mm/dd/yyyy");
            }
            var assetRequest = await _assetRequestRepository.GetById(dto.AssetRequestId);
            if (assetRequest is null)
            {
                throw new ValidationException($"Inventory assignment not found.");
            }
            if (assetRequest.IsDeleted)
            {
                throw new ValidationException($"Inventory assignment is already cancelled.");
            }

            if (assetRequest.Status == Domain.Enum.AssetRequestStatus.Approved)
            {
                var physicalVerification = new AssetPhysicalVerification
                {
                    AssetRequestId = dto.AssetRequestId,
                    Remarks = dto.Remarks,
                    CreatedBy = _httpContextProvider.GetCurrentUserId(),
                    Status = (PhysicalVerificationStatus)dto.Status,
                    VerifiedOn = DateOnly.Parse(dto.VerifiedOn),
                };
                await _physicalVerificationRepository.Create(physicalVerification);
                await _physicalVerificationRepository.SaveChanges();
                return physicalVerification;
            }
            throw new ValidationException($"Only active inventory assignment can be physically verified.");
        }

        public async Task<PagedList<PhysicalVerificationResponse>> FilterVerifications(BaseFilter filter, int assetRequestId)
        {
            var logs = await _physicalVerificationRepository.FindByCondition(x => x.AssetRequestId == assetRequestId);
            var assetInfo = (await _assetRequestRepository.GetById(assetRequestId)
                .ContinueWith(async x =>
                {
                    var assetRequestDetails = await x;
                    var assetDetails = await _assetRepository.GetById(assetRequestDetails.AssetId);
                    return (assetDetails.Name, assetRequestDetails.Quantity);
                })).Result;
            var assetName = assetInfo.Name;
            var quantity = assetInfo.Quantity;


            int recordsTotal = logs.Count();
            var filteredData = logs?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).ToList();

            var responseDtoList = new List<PhysicalVerificationResponse>();
            foreach (var f in filteredData)
            {
                responseDtoList.Add(new PhysicalVerificationResponse
                {
                    Id = f.Id,
                    AssetName = assetName,
                    AssetRequestId = f.AssetRequestId,
                    Remarks = f.Remarks,
                    Status = f.Status.DisplayString(),
                    VerifiedOn = f.VerifiedOn,
                    Quantity = quantity
                });
            }
            return new PagedList<PhysicalVerificationResponse>(responseDtoList, recordsTotal, filter.PageNumber, filter.PageSize);
        }
    }
}
