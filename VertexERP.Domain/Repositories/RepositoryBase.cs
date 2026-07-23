using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace VertexERP.Domain.Repositories
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected VertexERPDbContext VertexERPDbContext;

        public RepositoryBase(VertexERPDbContext repositoryContext)
        {
            VertexERPDbContext = repositoryContext;
        }

        public async Task<IQueryable<T>> FindAll(bool trackChanges) =>
            !trackChanges ?
             await Task.FromResult(VertexERPDbContext.Set<T>()
                .AsNoTracking()) :
              await Task.FromResult(VertexERPDbContext.Set<T>());

        public async Task<IQueryable<T>> FindByCondition(Expression<Func<T, bool>> expression,
        bool trackChanges) =>
            !trackChanges ?
              await Task.FromResult(VertexERPDbContext.Set<T>()
                .Where(expression)
                .AsNoTracking()) :
              await Task.FromResult(VertexERPDbContext.Set<T>()
                .Where(expression));

        public async Task Create(T entity) => await VertexERPDbContext.Set<T>().AddAsync(entity);

        public async Task Update(T entity)
        {
            await Task.FromResult(VertexERPDbContext.Set<T>().Update(entity));
        }

        public async Task Delete(T entity) => await Task.FromResult(VertexERPDbContext.Set<T>().Remove(entity));

        public async Task<T> GetById(int id)
        {
            return await Task.FromResult(VertexERPDbContext.Set<T>().Find(id));
        }
        public async Task AddRange(IEnumerable<T> entities) => await VertexERPDbContext.Set<T>().AddRangeAsync(entities);
        public void UpdateRange(IEnumerable<T> entities) => VertexERPDbContext.Set<T>().UpdateRange(entities);

        public async Task SaveChanges()
        {
            await VertexERPDbContext.SaveChangesAsync();
        }

        public  void DeleteRange(IEnumerable<T> entities)
        {
             VertexERPDbContext.Set<T>().RemoveRange(entities);
        }
    }
}
