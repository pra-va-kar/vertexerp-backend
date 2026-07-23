using Microsoft.AspNetCore.Identity;
using VertexERP.Common.Attributes;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.AppModule
{
    public class AppModuleService(IAppModuleRepository _moduleRepository, RoleManager<IdentityRole> _roleManager, UserManager<ApplicationUser> _userManager) : IAppModuleService
    {
        public async Task<string> AddModules(List<AddModuleDTO> dto)
        {
            var modules = new List<Domain.Entities.AppModule>();
            foreach (var module in dto)
            {
                var existingModule = (await _moduleRepository.FindByCondition(m => m.Id == module.ModuleId)).FirstOrDefault();
                if (existingModule == null) throw new BadRequestException("Module not found.");
                if (existingModule.IsActive) throw new BadRequestException("Module already activated.");
                existingModule.IsActive = true;
                existingModule.UpdatedOn = DateTimeOffset.Now;
                modules.Add(existingModule);
            }
            _moduleRepository.UpdateRange(modules);
            await _moduleRepository.SaveChanges();
            return $"Modules: {string.Join(", ", modules.Select(m => m.Name))} has been added.";
        }

        public async Task<List<AppModuleDTO>> GetModules()
        {
            var modules = (await _moduleRepository.FindAll()).Select(x => new AppModuleDTO
            {
                Id = x.Id,
                Name = x.Name,
                IsActive = x.IsActive
            }).ToList();
            return modules;
        }

        public async Task<string> DeactivateModules(List<AddModuleDTO> dto)
        {
            var modules = new List<Domain.Entities.AppModule>();
            foreach (var module in dto)
            {
                var existingModule = (await _moduleRepository.FindByCondition(m => m.Id == module.ModuleId)).FirstOrDefault();
                if (existingModule == null) throw new BadRequestException("Module not found.");
                if (!existingModule.IsActive) throw new BadRequestException("Module already deactivated.");
                existingModule.IsActive = false;
                existingModule.UpdatedOn = DateTimeOffset.Now;
                modules.Add(existingModule);
                await _moduleRepository.DeleteClaims(module.ModuleId);
            }
            _moduleRepository.UpdateRange(modules);
            await _moduleRepository.SaveChanges();
            return $"Modules: {string.Join(", ", modules.Select(m => m.Name))} has been deactivated.";
        }

        public async Task<string> AddModuleBasedRolePermissions(List<AddModulePermissionDTO> dtoList)
        {
            var constantResources = typeof(VEMSResource).GetFields();
            var constantActions = typeof(VEMSAction).GetFields();
            var createRoleClaims = new List<ApplicationRoleClaim>();
            var updateRoleClaims = new List<ApplicationRoleClaim>();
            foreach (var dto in dtoList)
            {
                var module = (await _moduleRepository.FindByCondition(m => m.Id == dto.ModuleId && m.IsActive)).FirstOrDefault();
                if (module == null)
                {
                    throw new BadRequestException($"Invalid Module ({dto.ModuleId}).");
                }
                foreach (var role in dto.Roles)
                {
                    var existingRole = await _roleManager.FindByIdAsync(role.RoleId);
                    if (existingRole == null)
                    {
                        throw new BadRequestException($"Invalid Role ({role}).");
                    }
                    foreach (var resource in role.Resources)
                    {
                        var validateResource = constantResources.Select(c => c.GetValue(null).ToString()).Contains(resource.Resource);
                        if (!validateResource)
                        {
                            throw new BadRequestException($"Invalid Resource ({resource.Resource}).");
                        }
                        foreach (var action in resource.Actions)
                        {
                            var validateAction = constantActions.Select(c => c.GetValue(null).ToString()).Contains(action.Action);
                            if (!validateAction)
                            {
                                throw new BadRequestException($"Invalid Resource ({action.Action}).");
                            }
                            var claim = $"Permissions.{resource.Resource}.{action.Action}";
                            var existingClaim = await _moduleRepository.CheckExistingClaims(role.RoleId, claim);
                            if (existingClaim != null && action.IsSelected)
                            {
                                updateRoleClaims.Add(existingClaim);
                            }
                            else
                            {
                                createRoleClaims.Add(new ApplicationRoleClaim()
                                {
                                    ModuleId = module.Id,
                                    RoleId = role.RoleId,
                                    ClaimType = "Permission",
                                    ClaimValue = claim,
                                });
                            }
                        }
                    }
                }
            }
            if (createRoleClaims.Any())
            {
                await _moduleRepository.AddPermissions(createRoleClaims);
            }
            if (updateRoleClaims.Any())
            {
                await _moduleRepository.UpdatePermissions(updateRoleClaims);
            }
            return ("Role based permission successfully added/updated.");
        }

        public async Task<List<ModulePermissionDTO>> GetModuleBaseRoleWisePermission(string loggedInUserId)
        {
            var loggedInUser = await _userManager.FindByIdAsync(loggedInUserId) ?? throw new BadRequestException("Invalid User.");
            var loggedInUserRoles = await _userManager.GetRolesAsync(loggedInUser);
            var roleName = loggedInUserRoles.FirstOrDefault();
            var loggedInUserRole = await _roleManager.FindByNameAsync(roleName);
            var modules = (await _moduleRepository.FindByCondition(m => m.IsActive)).ToList();
            var modulePermissionList = new List<ModulePermissionDTO>();
            var constantResources = typeof(VEMSResource).GetFields();
            var constantActions = typeof(VEMSAction).GetFields();
            foreach (var module in modules)
            {
                var roleClaims = (await _moduleRepository.GetRoleClaims(module.Id));
                var superAdminRole = await _roleManager.FindByNameAsync(RoleHelper.SuperAdmin);
                var roles = _roleManager.Roles.Select(r => r.Id);
                var rolesDtoList = new List<RolesDTO>();
                foreach (var role in roles)
                {
                    if (loggedInUserRoles.First() != RoleHelper.Admin)
                    {
                        if (loggedInUserRole?.Id != role)
                        {
                            continue;
                        }
                    }
                    var permissionDTOs = new List<ResourcesDTO>();
                    var superAdminClaims = roleClaims.Where(r => r.RoleId == superAdminRole.Id && r.ModuleId == module.Id).Select(r => r.ClaimValue);
                    var claims = roleClaims.Where(r => r.RoleId == role).Select(r => r.ClaimValue);
                    var permissionParts = superAdminClaims
                    .Select(r =>
                    {
                        string[] parts = r.Split('.');
                        return (
                            Resource: parts.Length > 1 ? parts[1] : string.Empty,
                            Action: parts.Length > 2 ? parts[2] : string.Empty
                        );
                    })
                    .ToList();
                    var resources = permissionParts.Select(p => p.Resource).ToList();
                    foreach (var constant in constantResources)
                    {
                        if (constant.IsLiteral && !constant.IsInitOnly)
                        {
                            var resource = (string)constant.GetValue(null);
                            if (!resources.Contains(resource))
                            {
                                continue;
                            }
                            var actionDtos = new List<ActionsDTO>();
                            foreach (var constantField in constantActions)
                            {
                                if (constantField.IsLiteral && !constantField.IsInitOnly)
                                {
                                    var action = (string)constantField.GetValue(null);
                                    var actionDto = new ActionsDTO()
                                    {
                                        Action = action
                                    };
                                    var claim = $"Permissions.{resource}.{action}";
                                    if (claims.Any(r => r.Equals(claim)))
                                    {
                                        actionDto.IsSelected = true;
                                    }
                                    else
                                    {
                                        actionDto.IsSelected = false;
                                    }
                                    actionDtos.Add(actionDto);
                                }
                            }
                            var resourceDto = new ResourcesDTO()
                            {
                                Resource = resource,
                                Actions = actionDtos
                            };
                            permissionDTOs.Add(resourceDto);
                        }
                    }
                    var rolesDto = new RolesDTO()
                    {
                        RoleId = role,
                        Resources = permissionDTOs
                    };
                    rolesDtoList.Add(rolesDto);
                }
                var moduleList = new ModulePermissionDTO()
                {
                    ModuleId = module.Id,
                    ModuleName = module.Name,
                    Roles = rolesDtoList
                };
                modulePermissionList.Add(moduleList);
            }
            return modulePermissionList;
        }
    }
}
