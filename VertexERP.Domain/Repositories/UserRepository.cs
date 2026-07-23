using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Domain.Repositories
{
    public class UserRepository : RepositoryBase<ApplicationUser>, IUserRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        private readonly TimeZoneInfo nepalTimeZone;
        public UserRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            _VertexERPDbContext = VertexERPDbContext;
        }

        public async Task<List<ApplicationUser>> GetByIds(List<string> ids)
        {
            return await Task.FromResult(_VertexERPDbContext.Users.Where(x => ids.Contains(x.Id)).ToList());
        }
    }
}