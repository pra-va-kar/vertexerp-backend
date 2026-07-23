using VertexERP.Domain.Response;

namespace VertexERP.Service.Category
{
    public interface ICategoryService
    {
        Task<PagedList<CategoryDto>> FilterCategory(BaseFilter filter);
        Task AddEditCategory(CategoryDto dto);
        Task DeleteCategory(int id);
        Task<bool> IsNameUnique(string Name, int? Id = null);
    }
}
