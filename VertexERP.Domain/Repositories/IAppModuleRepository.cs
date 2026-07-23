using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface IAppModuleRepository : IRepositoryBase<AppModule>
    {
        Task AddPermissions(List<ApplicationRoleClaim> applicationRoleClaims);
        Task UpdatePermissions(List<ApplicationRoleClaim> applicationRoleClaims);
        Task DeleteClaims(int moduleId);
        Task<List<Domain.Entities.ApplicationRoleClaim>> GetRoleClaims(int moduleId);
        Task<ApplicationRoleClaim> CheckExistingClaims(string roleId, string claims);
    }
}