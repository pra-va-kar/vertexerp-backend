using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Domain.Repositories
{
    public class VenderRepository : RepositoryBase<Vender>, IVenderRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        private readonly TimeZoneInfo nepalTimeZone;
        public VenderRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            _VertexERPDbContext = VertexERPDbContext;
        }

        public async Task<List<Vender>> FindByIds(List<int> ids)
        {
            return await Task.FromResult((_VertexERPDbContext.Venders.Where(x => ids.Contains(x.Id))).ToList());
        }
    }
}
