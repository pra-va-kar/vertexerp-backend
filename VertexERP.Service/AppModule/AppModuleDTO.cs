namespace VertexERP.Service.AppModule
{
    public class AppModuleDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }

    public class ModulePermissionDTO
    {
        public int ModuleId { get; set; }
        public string? ModuleName { get; set; }
        public List<RolesDTO> Roles { get; set; }
    }
    public class RolesDTO
    {
        public required string RoleId { get; set; }
        public List<ResourcesDTO> Resources { get; set; }
    }
    public class ResourcesDTO
    {
        public required string Resource { get; set; }
        public List<ActionsDTO> Actions { get; set; }

    }
    public class ActionsDTO
    {
        public required string Action { get; set; }
        public bool IsSelected { get; set; }
    }

    public class AddModulePermissionDTO
    {
        public int ModuleId { get; set; }
        public List<RolesDTO> Roles { get; set; }
    }

    public class AddModuleDTO
    {
        public int ModuleId { get; set; }
    }
}
