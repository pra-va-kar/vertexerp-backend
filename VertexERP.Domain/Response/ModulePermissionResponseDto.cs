using System.Net;

namespace VertexERP.Domain.Response
{
    public class ModulePermissionResponseDto
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public List<RoleDto> Roles { get; set; }
    }
    public class RoleDto
    {
        public string RoleId { get; set; }
        public List<ResourceResponseDto> Resources { get; set; }
    }
    public class ResourceResponseDto
    {
        public string Name { get; set; }
        public List<ActionResponseDto> Actions { get; set; }
    }
    public class ActionResponseDto
    {
        public string Name { get; set; }
    }

}
