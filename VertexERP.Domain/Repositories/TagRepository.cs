using VertexERP.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class TagRepository : RepositoryBase<Tag>, ITagRepository
    {
        private readonly VertexERPDbContext _context;

        public TagRepository(VertexERPDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<Tag>> GetTagsByIdsAsync(List<int> tagId)
        {
            return await _context.Tags.Where(t => tagId.Contains(t.Id)).ToListAsync();
        }
    }
}
