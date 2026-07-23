using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public interface IVenderRepository : IRepositoryBase<Vender>
    {
        Task<List<Vender>> FindByIds(List<int> ids);
    }
}
