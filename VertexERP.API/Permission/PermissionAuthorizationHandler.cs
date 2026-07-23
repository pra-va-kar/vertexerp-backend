using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace VertexERP.API.Permission
{
    internal class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IConfiguration _configuration;

        public PermissionAuthorizationHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            if (context.User == null)
            {
                return;
            }
            var isSuperAdmin = context.User.Claims.Any(x => x.Type == ClaimTypes.Role && x.Value == "SuperAdmin");
            var issuer = _configuration["JWT:ValidIssuer"];
            var permissionss = context.User.Claims.Where(x => x.Type == "Permission" &&
                                                            x.Value == requirement.Permission &&
                                                            x.Issuer == issuer);
            if (isSuperAdmin || permissionss.Any())
            {
                context.Succeed(requirement);
                return;
            }
        }
    }
}
