using System.Linq.Expressions;

namespace VertexERP.Domain.Repositories
{
    public interface IRepositoryBase<T>
    {
        Task<IQueryable<T>> FindAll(bool trackChanges = false);
        Task<IQueryable<T>> FindByCondition(Expression<Func<T, bool>> expression, bool trackChanges = false);
        Task<T> GetById(int id);
        Task Create(T entity);
        Task Update(T entity);
        Task Delete(T entity);
        Task SaveChanges();
        Task AddRange(IEnumerable<T> entities);
        void UpdateRange(IEnumerable<T> entities);
        void DeleteRange(IEnumerable<T> entities);

    }
}
