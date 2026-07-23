using Microsoft.EntityFrameworkCore;
using VertexERP.Domain;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using static Microsoft.AspNetCore.Internal.AwaitableThreadPool;

namespace VertexERP.Service.AssetCategory
{
    public class AssetCategoryService : IAssetCategoryService
    {
        private readonly IAssetCategoryRepository _assetCategoryRepository;
        private readonly VertexERPDbContext _vertexERPDb;
        private readonly IAssetRepository _assetRepository;
        private readonly IAssetRequestRepository _assetRequestRepository;

        public AssetCategoryService(IAssetCategoryRepository assetCategoryRepository,
            VertexERPDbContext vertexERPDb,
            IAssetRepository assetRepository,
            IAssetRequestRepository assetRequestRepository)
        {
            _assetCategoryRepository = assetCategoryRepository;
            _vertexERPDb = vertexERPDb;
            _assetRepository = assetRepository;
            _assetRequestRepository = assetRequestRepository;
        }
        public async Task<string> AddEditAssetCategory(AssetCategoryDTO dto)
        {
            //if (dto.Id.HasValue && dto.Id > 0)
            //{
            //    var existingCategory = await _assetCategoryRepository.GetById(dto.Id.Value);
            //    if (existingCategory == null)
            //    {
            //        throw new KeyNotFoundException("Asset category not found.");
            //    }

            //    existingCategory.Name = dto.Name;
            //    existingCategory.Type = dto.Type;
            //    existingCategory.UpdatedOn = DateTimeOffset.Now;
            //    await _assetCategoryRepository.Update(existingCategory);
            //    await _assetCategoryRepository.SaveChanges();
            //    return $"{existingCategory.Name} has been updated.";
            //}
            //else
            //{
            var assetCategories = (await _assetCategoryRepository.FindByCondition(ac => ac.Type == dto.Type)).Any();
            if (assetCategories)
            {
                var category = new Domain.Entities.AssetCategory
                {
                    Name = dto.Name,
                    Type = dto.Type,
                    CreatedOn = DateTimeOffset.Now
                };
                await _assetCategoryRepository.Create(category);
                await _assetCategoryRepository.SaveChanges();
                return $"{category.Name} has been created.";
            }
            using (var transaction = _vertexERPDb.Database.BeginTransaction())
            {
                try
                {
                    var category = new Domain.Entities.AssetCategory
                    {
                        Name = dto.Name,
                        Type = dto.Type,
                        CreatedOn = DateTimeOffset.Now
                    };
                    var otherCategpry = new Domain.Entities.AssetCategory
                    {
                        Name = "Others",
                        Type = dto.Type,
                        CreatedOn = DateTimeOffset.Now
                    };
                    await _assetCategoryRepository.Create(category);
                    await _assetCategoryRepository.Create(otherCategpry);
                    await _assetCategoryRepository.SaveChanges();
                    var assets = await (await _assetRepository.FindByCondition(a => a.CategoryId == null && a.Type == dto.Type))
                        .ExecuteUpdateAsync(x => x.SetProperty(a => a.CategoryId, otherCategpry.Id));
                    transaction.Commit();
                    return $"{category.Name} has been created.";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
        }

        public async Task<string> DeleteAssetCategory(int assetCategoryId)
        {
            var category = await _assetCategoryRepository.GetById(assetCategoryId);
            if (category == null)
            {
                throw new KeyNotFoundException("Category not found.");
            }
            await _assetCategoryRepository.Delete(category);
            await _assetCategoryRepository.SaveChanges();
            var assets = (await _assetRepository.FindByCondition(a => a.CategoryId == assetCategoryId))
                .ExecuteUpdateAsync(x => x.SetProperty(a => a.CategoryId, a => null));
            return $"{category.Name} has been deleted.";
        }

        public async Task<PagedList<AssetCategoryResponseDTO>> FilterAssetCategory(BaseFilter filter)
        {
            var categories = await _assetCategoryRepository.FindAll();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                categories = categories.Where(x => x.Name.ToLower().Contains(filter.SearchTerm.ToLower()));
            }
            int recordsTotal = categories.Count();

            var paginatedCategories = categories.OrderByDescending(c => c.Id)
                                                .Skip((filter.PageNumber - 1) * filter.PageSize)
                                                .Take(filter.PageSize)
                                                .ToList();

            var categoryDtoList = paginatedCategories.Select(c => new AssetCategoryResponseDTO
            {
                Id = c.Id,
                Name = c.Name,
                Type = c.Type
            }).ToList();

            return new PagedList<AssetCategoryResponseDTO>(categoryDtoList, recordsTotal, filter.PageNumber, filter.PageSize);
        }
        public async Task<bool> IsNameUnique(string Name, AssetType type, int? Id = null)
        {
            var filter = await _assetCategoryRepository.FindByCondition(x => x.Name.Trim().ToLower() == Name.Trim().ToLower() && x.Type == type && (Id == null || x.Id != Id));
            return !filter.Any();
        }

        public async Task<List<AssetCategoryDropDownDTO>> GetAssetCategoriesList(AssetType assetType)
        {
            return ((await _assetCategoryRepository.FindByCondition(ac => ac.Type == assetType)).Select(x => new AssetCategoryDropDownDTO
            {
                Id = x.Id,
                Name = x.Name
            })).ToList();
        }
        public async Task<List<TypeWiseAssetCategoryDTO>> GetAssetsUnderCategories()
        {
            var types = Enum.GetValues(typeof(AssetType)).Cast<AssetType>().ToList();
            var assetCategories = (await _assetCategoryRepository.FindAll()).ToList();
            var assets = (await _assetRepository.FindByCondition(a => !a.IsDeleted)).ToList();
            var assetRequests = (await _assetRequestRepository.FindByCondition(ar => ar.Status == AssetRequestStatus.Approved)).ToList();
          
            var result = types.Select(x =>
            {
                var assetsWithCategory = from asset in assets
                                         join category in assetCategories on asset.CategoryId equals category.Id into categoryGroup
                                         from category in categoryGroup.DefaultIfEmpty()
                                         select new
                                         {
                                             Asset = asset,
                                             CategoryName = category?.Name
                                         };
                var categorizedAssets = assetsWithCategory
                    .Where(ac => ac.Asset.Type == x && ac.CategoryName != null)
                    .GroupBy(ac => ac.CategoryName)
                    .Select(g => new AssetsUnderCategoriesDTO
                    {
                        CategoryName = g.Key,
                        Assets = g.Select(ac => new AssetDTO
                        {
                            Id = ac.Asset.Id,
                            Name = ac.Asset.Name,
                            Type = ac.Asset.Type,
                            CategoryId = ac.Asset.CategoryId,
                            UnitType = ac.Asset.UnitType,
                            UnitTypeName = Enum.GetName(typeof(UnitType), ac.Asset.UnitType),
                            Total = (int)ac.Asset.Quantity,
                            Available = (int)ac.Asset.Quantity - (int)assetRequests
                                .Where(ar => ar.AssetId == ac.Asset.Id)
                                .Select(ar => ar.Quantity)
                                .Sum(),
                            Description = ac.Asset.Description
                        }).ToList()
                    }).ToList();
                var uncategorizedAssets = assetsWithCategory
                    .Where(ac => ac.Asset.Type == x && ac.CategoryName == null)
                    .Select(ac => new AssetDTO
                    {
                        Id = ac.Asset.Id,
                        Name = ac.Asset.Name,
                        Type = ac.Asset.Type,
                        CategoryId = ac.Asset.CategoryId,
                        UnitType = ac.Asset.UnitType,
                        UnitTypeName = Enum.GetName(typeof(UnitType), ac.Asset.UnitType),
                        Total = (int)ac.Asset.Quantity,
                        Available = (int)ac.Asset.Quantity - (int)assetRequests
                            .Where(ar => ar.AssetId == ac.Asset.Id)
                            .Select(ar => ar.Quantity)
                            .Sum(),
                        Description = ac.Asset.Description
                    }).ToList();

                return new TypeWiseAssetCategoryDTO
                {
                    AssetType = Enum.GetName(typeof(AssetType), x),
                    Categories = categorizedAssets.Any() ? categorizedAssets : null,
                    Assets = categorizedAssets.Any() ? null : uncategorizedAssets
                };
            }).ToList();
            return result;
        }
    }
}
