using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public interface IRoleMenuRepository : IRepositoryBase<RoleMenu>
    {
        List<string?> GetValidRoles();
    }
}
