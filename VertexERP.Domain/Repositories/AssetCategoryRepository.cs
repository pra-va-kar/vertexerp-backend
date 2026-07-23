using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class AssetCategoryRepository : RepositoryBase<AssetCategory>, IAssetCategoryRepository
    {
        public AssetCategoryRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {
        }
    }
}
