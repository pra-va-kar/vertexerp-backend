using System.ComponentModel.DataAnnotations;
using Org.BouncyCastle.Asn1.Sec;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Domain;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.AssetBalance;

namespace VertexERP.Service.Asset
{
    public class AssetService : IAssetService
    {
        private readonly IAssetRepository _assetRepository;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IAssetRequestRepository _assetRequestRepository;
        private readonly IAssetBalanceService _assetBalanceService;
        private readonly IAssetCategoryRepository _assetCategoryRepository;
        private readonly IAssetRequestLogRepository _assetRequestLogRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly VertexERPDbContext _vertexERPDbContext;

        public AssetService(IAssetRepository assetRepository, IHttpContextProvider httpContextProvider, IAssetRequestRepository assetRequestRepository, IAssetBalanceService assetBalanceService,
            IAssetCategoryRepository assetCategoryRepository, IAssetRequestLogRepository assetRequestLogRepository, IEmployeeRepository employeeRepository, VertexERPDbContext vertexERPDbContext)
        {
            _assetRepository = assetRepository;
            _httpContextProvider = httpContextProvider;
            _assetRequestRepository = assetRequestRepository;
            _assetBalanceService = assetBalanceService;
            _assetCategoryRepository = assetCategoryRepository;
            _assetRequestLogRepository = assetRequestLogRepository;
            _employeeRepository = employeeRepository;
            _vertexERPDbContext = vertexERPDbContext;
        }

        public async Task<PagedList<Domain.Entities.Asset>> FilterAssets(BaseFilter filter)
        {
            var assets = await _assetRepository.FindByCondition(x => x.IsDeleted == false);
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                assets = assets.Where(x => x.Name.ToLower().Contains(filter.SearchTerm.ToLower()));
            }
            int recordsTotal = assets?.Count() ?? 0;
            var filteredData = assets?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize)?.Take(filter.PageSize)?.ToList() ?? new List<Domain.Entities.Asset>();

            return new PagedList<Domain.Entities.Asset>(filteredData, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task<string> AddEditAsset(AssetRequestCreateDto dto)
        {
            if (dto.Id > 0)
            {
                var asset = await _assetRepository.GetById(dto.Id);
                var balance = await _assetBalanceService.GetBalance(dto.Id);
                var balanceRemain = asset.Quantity - balance.Balance;
                if (asset == null || asset.IsDeleted)
                {
                    throw new ValidationException("Asset not found.");
                }
                if (dto.Quantity < balanceRemain)
                {
                    throw new ValidationException("Quantity cannot be less than balance Remaining");
                }
                if (dto.CategoryId != null)
                {
                    var assetCategories = (await _assetCategoryRepository.FindByCondition(ac => ac.Id == dto.CategoryId)).FirstOrDefault() ?? throw new BadRequestException("Asset Category not found");
                    asset.CategoryId = dto.CategoryId;
                }
                else
                {
                    var category = (await _assetCategoryRepository.FindByCondition(ac => ac.Type == dto.Type && ac.Name == "Others")).FirstOrDefault();
                    if (category != null)
                    {
                        asset.CategoryId = category.Id;
                    }
                    else
                    {
                        asset.CategoryId = null;
                    }
                }
                asset.UpdatedBy = _httpContextProvider.GetCurrentUserId();
                asset.UpdatedOn = DateTime.Now;
                asset.Name = dto.Name;
                asset.Description = dto.Description == null ? "" : dto.Description;
                asset.Quantity = dto.Quantity;
                asset.Type = dto.Type;
                asset.UnitType = dto.UnitType;
                await _assetRepository.Update(asset);
                await _assetRepository.SaveChanges();
                return ($"{asset.Name} has been updated.");
            }
            else
            {
                var asset = new Domain.Entities.Asset
                {
                    Name = dto.Name,
                    Type = dto.Type,
                    Description = dto.Description == null ? "" : dto.Description,
                    UnitType = dto.UnitType,
                    Quantity = dto.Quantity,
                    CreatedBy = _httpContextProvider.GetCurrentUserId(),
                    CreatedOn = DateTimeOffset.Now
                };
                if (dto.CategoryId != null)
                {
                    var assetCategories = (await _assetCategoryRepository.FindByCondition(ac => ac.Id == dto.CategoryId)).FirstOrDefault() ?? throw new BadRequestException("Asset Category not found");
                    asset.CategoryId = dto.CategoryId;
                }
                else
                {
                    var category = (await _assetCategoryRepository.FindByCondition(ac => ac.Type == dto.Type && ac.Name == "Others")).FirstOrDefault();
                    if (category != null)
                    {
                        asset.CategoryId = category.Id;
                    }
                    else
                    {
                        asset.CategoryId = null;
                    }
                }
                await _assetRepository.Create(asset);
                await _assetRepository.SaveChanges();
                return ($"{asset.Name} has been created.");
            }
        }

        public async Task DeleteAsset(int id)
        {
            var asset = await _assetRepository.GetById(id);
            if (asset == null)
            {
                throw new ValidationException("Inventory not found.");
            }
            var assetRequests = (await _assetRequestRepository.FindByCondition(x => x.AssetId == id && x.Status == Domain.Enum.AssetRequestStatus.Approved && x.IsDeleted == false));
            if (assetRequests.Any())
            {
                throw new ValidationException("Assigned Asset cannot be deleted.");
            }
            if (!asset.IsDeleted)
            {
                asset.IsDeleted = true;
                await _assetRepository.Update(asset);
                await _assetRepository.SaveChanges();
            }
            else
            {
                throw new ValidationException("Asset has already been deleted.");
            }
        }

        public async Task<Domain.Entities.Asset> Find(int id)
        {
            var asset = await _assetRepository.GetById(id);
            return asset;
        }

        public async Task<bool> IsNameUnique(string Name, int? Id = null)
        {
            var filter = await _assetRepository.FindByCondition(x => x.Name.Trim().ToLower() == Name.Trim().ToLower() && (Id == null || x.Id != Id) && x.IsDeleted == false);
            return !filter.Any();
        }

        public async Task<bool> IsCodeUnique(string Code, int? Id = null)
        {
            var filter = await _assetRepository.FindByCondition(x => (Id == null || x.Id != Id));
            return !filter.Any();
        }

        public async Task<int> GetAllAssetCount()
        {
            var asssets = (await _assetRepository.FindByCondition(x => x.IsDeleted == false)).Count();
            return asssets;
        }

        public async Task<string> AssignAssets(AssetAssignDTO dto, string loggedInUserId)
        {
            var distinctEmployee = dto.AssignTo.Distinct(d => d.EmployeeId).ToList();
            var dtoAssetIds = dto.Assets.Select(a => a.AssetId).ToList();
            var assets = await _assetRepository.FindByCondition(a => !a.IsDeleted);
            var validAssetsIds = assets.Where(a => dtoAssetIds.Contains(a.Id)).Select(a => a.Id).ToList();
            bool areAssetsEqual = !validAssetsIds.Except(dtoAssetIds).Any() && !dtoAssetIds.Except(validAssetsIds).Any();
            if (areAssetsEqual)
            {
                var assetRequestLogs = new List<Domain.Entities.AssetRequestLog>();
                using (var transaction = _vertexERPDbContext.Database.BeginTransaction())
                {
                    try
                    {
                        foreach (var data in dto.Assets)
                        {
                            if (data.Quantity == 0)
                            {
                                throw new Exception("Quantity cannot be zero.");
                            }
                            var asset = assets.Where(a => a.Id == data.AssetId).FirstOrDefault();
                            foreach (var item in distinctEmployee)
                            {
                                var assetRequestedQuantity = (await _assetRequestRepository.FindByCondition(ar => ar.AssetId == asset.Id &&
                                                    (ar.Status == Domain.Enum.AssetRequestStatus.Approved || ar.Status == Domain.Enum.AssetRequestStatus.Approved))).Select(ar => ar.Quantity).Sum();
                                var balance = (int)asset.Quantity - (int)assetRequestedQuantity;
                                if (balance < data.Quantity)
                                {
                                    throw new BadRequestException($"{data.Quantity - balance} {asset.UnitType} of {asset.Name} is more than the available quantity.");
                                }
                                var employeeUserId = (await _employeeRepository.FindByCondition(e => e.Id == item.EmployeeId)).Select(e => e.UserId).FirstOrDefault() ?? throw new BadRequestException("Employee not found."); ;
                                var assetRequest = new Domain.Entities.AssetRequest
                                {
                                    AssetId = data.AssetId,
                                    ApprovalRemarks = dto.Remarks ?? "Assigned by HR.",
                                    Approver = loggedInUserId,
                                    ApprovedOn = dto.AssignedDate,
                                    CreatedBy = loggedInUserId,
                                    CreatedOn = DateTimeOffset.Now,
                                    Status = Domain.Enum.AssetRequestStatus.Approved,
                                    Quantity = data.Quantity,
                                    RequestedBy = employeeUserId,
                                    RequestedOn = dto.AssignedDate
                                };
                                await _assetRequestRepository.Create(assetRequest);
                                await _assetRequestRepository.SaveChanges();
                                assetRequestLogs.Add(new Domain.Entities.AssetRequestLog
                                {
                                    AssetRequestId = assetRequest.Id,
                                    Requester = employeeUserId,
                                    Approver = loggedInUserId,
                                    CreatedBy = loggedInUserId,
                                    CreatedOn = DateTimeOffset.Now,
                                    Status = Domain.Enum.AssetRequestStatus.Assigned,
                                    Remarks = dto.Remarks ?? "Assigned by HR"
                                });
                                assetRequestLogs.Add(new Domain.Entities.AssetRequestLog
                                {
                                    AssetRequestId = assetRequest.Id,
                                    Requester = employeeUserId,
                                    Approver = loggedInUserId,
                                    CreatedBy = loggedInUserId,
                                    CreatedOn = DateTimeOffset.Now,
                                    Status = Domain.Enum.AssetRequestStatus.Approved,
                                    Remarks = dto.Remarks ?? "Approved by HR"
                                });
                            }
                        }
                        await _assetRequestLogRepository.AddRange(assetRequestLogs);
                        await _assetRequestLogRepository.SaveChanges();
                        transaction.Commit();
                        return ("Assets have been assigned.");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
            }
            else
            {
                var invalidAssetIds = dtoAssetIds.Except(validAssetsIds).ToList();
                throw new BadRequestException($"Assets {string.Join(',', invalidAssetIds)} invalid.");
            }
        }

    }
}
