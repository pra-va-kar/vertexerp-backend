using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VertexERP.Domain.Repositories
{
    public class RoleMenuRepository : RepositoryBase<RoleMenu>, IRoleMenuRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        public RoleMenuRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            _VertexERPDbContext = VertexERPDbContext;
        }

        public List<string?> GetValidRoles()
        {
            return _VertexERPDbContext.Roles.Select(r => r.Name).ToList() ?? [];
        }
    }
}