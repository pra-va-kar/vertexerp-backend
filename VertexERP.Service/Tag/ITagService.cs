using VertexERP.Domain.Response;

namespace VertexERP.Service.Tag
{
    public interface ITagService
    {
        Task<TagResponse> GetById(int id);
        Task<PagedList<Domain.Entities.Tag>> FilterTag(BaseFilter filter);
        Task<string> Create(TagDTO tagDTO);
        Task<TagResponse> Update(TagResponse dto);
        Task<string> Delete(int Id);
    }
}