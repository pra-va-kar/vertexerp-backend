using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;

namespace VertexERP.Service.Tag
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }
        public async Task<string> Create(TagDTO tagDTO)
        {
            var tag = new Domain.Entities.Tag()
            {
                Title = tagDTO.Title
            };
            await _tagRepository.Create(tag);
            await _tagRepository.SaveChanges();
            return ($"{tag.Title} tag has been created");
        }

        public async Task<string> Delete(int Id)
        {
            var tag = (await _tagRepository.FindByCondition(x => x.Id == Id)).FirstOrDefault();
            if (tag == null)
            {
                return ("Tag Not Found");
            }
            await _tagRepository.Delete(tag);
            await _tagRepository.SaveChanges();
            return ($"{tag.Title} tag has been deleted.");

        }

        public async Task<PagedList<Domain.Entities.Tag>> FilterTag(BaseFilter filter)
        {
            var tag = await _tagRepository.FindAll();
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                tag = tag.Where(x => x.Title.ToLower().Contains(filter.SearchTerm.ToLower()));
            }
            int recordsTotal = tag?.Count() ?? 0;
            var filteredData = tag?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize)?.Take(filter.PageSize)?.ToList() ?? new List<Domain.Entities.Tag>();

            return new PagedList<Domain.Entities.Tag>(filteredData, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task<TagResponse> GetById(int Id)
        {
            var tag = (await _tagRepository.FindByCondition(x => x.Id == Id)).FirstOrDefault() ?? throw new Exception("Tag not found.");
            return new TagResponse
            {
                Id = tag.Id,
                Title = tag.Title,
            };
        }

        public async Task<TagResponse> Update(TagResponse dto)
        {
            var tag = _tagRepository.FindByCondition(x => x.Id == dto.Id).Result.FirstOrDefault();
            if (tag == null)
            {
                throw new KeyNotFoundException("Tag not found.");
            }
            tag.Title = dto.Title;
            await _tagRepository.Update(tag);
            await _tagRepository.SaveChanges();
            return new TagResponse
            {
                Id = dto.Id,
                Title = dto.Title,
            };
        }

    }
}
