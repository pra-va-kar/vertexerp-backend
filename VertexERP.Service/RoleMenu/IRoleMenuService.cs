namespace VertexERP.Service.RoleMenu
{
    public interface IRoleMenuService
    {
        Task<List<Domain.Entities.RoleMenu>> Find(string role);
        List<string>? GetValidRolesAsync();
    }
}
