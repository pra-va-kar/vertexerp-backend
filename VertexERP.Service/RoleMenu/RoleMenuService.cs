using VertexERP.Domain.Repositories;

namespace VertexERP.Service.RoleMenu
{
    public class RoleMenuService : IRoleMenuService
    {
        private readonly IRoleMenuRepository _roleMenuRepository;
        public RoleMenuService(IRoleMenuRepository roleMenuRepository)
        {
            _roleMenuRepository = roleMenuRepository;
        }

        public async Task<List<Domain.Entities.RoleMenu>> Find(string role)
        {
            var menuRoles = await _roleMenuRepository.FindByCondition(x => x.Role.ToLower() == role.ToLower());
            return menuRoles.ToList();
        }

        public List<string>? GetValidRolesAsync()
        {
            return _roleMenuRepository.GetValidRoles()!;
        }
    }
}
