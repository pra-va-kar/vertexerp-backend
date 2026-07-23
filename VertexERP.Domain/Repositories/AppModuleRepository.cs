using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VertexERP.Common.Attributes;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class AppModuleRepository(VertexERPDbContext _context, RoleManager<IdentityRole> _roleManager) : RepositoryBase<AppModule>(_context), IAppModuleRepository
    {
        public async Task AddPermissions(List<ApplicationRoleClaim> applicationRoleClaims)
        {
            try
            {
                await _context.RoleClaims.AddRangeAsync(applicationRoleClaims);
                _context.SaveChanges();
                return;
            }
            catch (Exception ex)
            {
                throw new BadRequestException("Error while adding claims.");
            }
        }
        public async Task UpdatePermissions(List<ApplicationRoleClaim> applicationRoleClaims)
        {
            try
            {
                _context.RoleClaims.UpdateRange(applicationRoleClaims);
                _context.SaveChanges();
                return;
            }
            catch (Exception ex)
            {
                throw new BadRequestException("Error while adding claims.");
            }
        }
        public async Task DeleteClaims(int moduleId)
        {
            try
            {
                var role = _roleManager.Roles.Where(r => r.Name == RoleHelper.SuperAdmin).FirstOrDefault();
                await (_context.RoleClaims.Where(x => x.ModuleId == moduleId && x.RoleId != role.Id).ExecuteDeleteAsync());
                return;
            }
            catch (Exception ex)
            {
                throw new BadRequestException("Error while deleting claims."); ;
            }
        } 

        public async Task<List<Domain.Entities.ApplicationRoleClaim>> GetRoleClaims(int moduleId)
        {
            var claims = _context.RoleClaims.Where(r => r.ModuleId == moduleId);
            return claims.ToList();
        }

        public async Task<ApplicationRoleClaim> CheckExistingClaims(string roleId, string claims)
        {
            var existingClaims = _context.RoleClaims.Where(rc => rc.RoleId == roleId && rc.ClaimValue == claims).FirstOrDefault();
            return existingClaims;
        }
    }
}
