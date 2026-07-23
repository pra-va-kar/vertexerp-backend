using Microsoft.AspNetCore.Authorization;
using VertexERP.Common.Attributes;

namespace VertexERP.API.Attributes
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(string action, string resource) =>
            Policy = VEMSPermission.NameFor(action, resource);
    }
}
