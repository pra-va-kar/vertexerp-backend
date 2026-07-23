using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public interface IUserRepository : IRepositoryBase<ApplicationUser>
    {
        Task<List<ApplicationUser>> GetByIds(List<string> ids);
    }
}

