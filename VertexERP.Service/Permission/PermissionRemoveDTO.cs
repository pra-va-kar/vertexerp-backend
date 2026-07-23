namespace VertexERP.Service.Permission
{
    public class PermissionRemoveDTO
    {
        public string? RoleId { get; set; }
        public List<ResourceRemoveDto> Resources { get; set; }
    }

    public class ResourceRemoveDto
    {
        public string Name { get; set; }
        public List<ActionRemoveDto> Actions { get; set; } 
    }

    public class ActionRemoveDto
    {
        public string Name { get; set; }
    }
}
