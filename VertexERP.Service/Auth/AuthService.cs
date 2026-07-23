using VertexERP.Domain.Entities;
using VertexERP.Service.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Data;
using VertexERP.Common.Response;
using System.Text.Json;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.Auth
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IConfiguration _configuration;
        private readonly IEmployeeRepository _employeeRepository;
        public AuthService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration, IEmployeeRepository employeeRepository = null)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            _configuration = configuration;
            _employeeRepository = employeeRepository;
        }

        public async Task<LoginResponseDTO> Login(LoginDTO credential)
        {
            var user = await userManager.FindByEmailAsync(credential.Email);
            var employee = (await _employeeRepository.FindByCondition(x=> x.UserId == user.Id)).ToList(); 
            if (user != null)
            {
                if (user.IsActive)
                {

                    if (await userManager.CheckPasswordAsync(user, credential.Password))
                    {
                        var userRoles = await userManager.GetRolesAsync(user);

                        var authClaims = new List<Claim>
                        {
                            new Claim(ClaimTypes.Name, user.UserName),
                            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        };
                        
                        // Add custom claim for AspNetUserId
                        authClaims.Add(new Claim("Id", user.Id));
                        authClaims.Add(new Claim("FullName", user?.FullName ?? string.Empty));
                        authClaims.Add(new Claim("IsReferenceMaterialCompleted", (employee?.FirstOrDefault()?.IsReferenceMaterialCompleted ?? false).ToString()));
                        var userPermissions = new List<string>();
                        foreach (var userRole in userRoles)
                        {
                            authClaims.Add(new Claim(ClaimTypes.Role, userRole));
                            var appRole = roleManager.Roles.SingleOrDefault(x => x.NormalizedName == userRole.ToUpper());
                            var roleClaims = await roleManager.GetClaimsAsync(appRole);
                            userPermissions.AddRange(roleClaims.Select(x => x.Value));
                        }
                        string permissionsJson = JsonSerializer.Serialize(userPermissions);
                        var permissions = new Claim("Permission", permissionsJson, JsonClaimValueTypes.Json);
                        authClaims.Add(permissions);
                        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));
                        
                        var token = new JwtSecurityToken(
                            issuer: _configuration["JWT:ValidIssuer"],
                            audience: _configuration["JWT:ValidAudience"],
                            expires: DateTime.Now.AddDays(30),
                            claims: authClaims,
                            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                            );
                        return new LoginResponseDTO
                        {
                            TempPassChanged = user!.HasTempPasswordChanged ?? false,
                            Token = new JwtSecurityTokenHandler().WriteToken(token),
                            Expiration = token.ValidTo
                        };
                    }
                    throw new ValidationException("Invalid Password.");
                }
                throw new ValidationException("User not found.");
            }
            throw new ValidationException("Email not found.");
        }

    }
}
