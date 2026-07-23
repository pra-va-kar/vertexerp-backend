namespace VertexERP.Service.AppModule
{
    public interface IAppModuleService
    {
        Task<string> AddModules(List<AddModuleDTO> dto);
        Task<List<AppModuleDTO>> GetModules();
        Task<string> DeactivateModules(List<AddModuleDTO> dto);
        Task<string> AddModuleBasedRolePermissions(List<AddModulePermissionDTO> dtoList);
        Task<List<ModulePermissionDTO>> GetModuleBaseRoleWisePermission(string loggedInUserId);
    }
}