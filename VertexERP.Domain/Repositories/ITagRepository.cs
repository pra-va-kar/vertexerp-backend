using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public interface ITagRepository : IRepositoryBase<Tag>
    {
        Task<List<Tag>> GetTagsByIdsAsync(List<int> tagId);
    }
}