using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;

namespace VertexERP.Service.Category
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository) 
        {
            _categoryRepository = categoryRepository;
        }

        public async Task AddEditCategory(CategoryDto dto)
        {
            if (dto.Id.HasValue && dto.Id > 0)
            {
                var existingCategory = await _categoryRepository.GetById(dto.Id.Value);
                if (existingCategory == null)
                {
                    throw new KeyNotFoundException("Category not found.");
                }

                existingCategory.CategoryName = dto.Name;
                await _categoryRepository.Update(existingCategory);
                await _categoryRepository.SaveChanges();
            }
            else
            {
                var category = new Domain.Entities.Category
                {
                    CategoryName = dto.Name,
                };
                await _categoryRepository.Create(category);
                await _categoryRepository.SaveChanges();
            }
        }

        public async Task DeleteCategory(int id)
        {
            var category = await _categoryRepository.GetById(id);
            if(category == null)
            {
                throw new KeyNotFoundException("Category not found.");
            }
            await _categoryRepository.Delete(category);
            await _categoryRepository.SaveChanges();
        }

        public async Task<PagedList<CategoryDto>> FilterCategory(BaseFilter filter)
        {
            var categories = await _categoryRepository.FindAll();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                categories = categories.Where(x => x.CategoryName.ToLower().Contains(filter.SearchTerm.ToLower()));
            }
            int recordsTotal = categories.Count();

            var paginatedCategories = categories.OrderByDescending(c => c.Id)
                                                .Skip((filter.PageNumber - 1) * filter.PageSize)
                                                .Take(filter.PageSize)
                                                .ToList();

            var categoryDtoList = paginatedCategories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.CategoryName
            }).ToList();

            return new PagedList<CategoryDto>(categoryDtoList, recordsTotal, filter.PageNumber, filter.PageSize);
        }
        public async Task<bool> IsNameUnique(string Name, int? Id = null)
        {
            var filter = await _categoryRepository.FindByCondition(x => x.CategoryName.Trim().ToLower() == Name.Trim().ToLower() && (Id == null || x.Id != Id));
            return !filter.Any();
        }

    }
}
