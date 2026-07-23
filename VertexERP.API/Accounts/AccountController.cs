using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.API.Attributes;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.Auth;
using VertexERP.Service.EmailService;
using VertexERP.Service.EmployeeService;
using VertexERP.Service.RevokedToken;
using VertexERP.Service.User;

namespace VertexERP.API.Accounts
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly Serilog.ILogger _logger;
        private readonly IEmailSender _emailSender;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IEmployeeService _employeeService;
        private readonly IRoleMenuRepository _roleMenuRepository;
        private readonly IRevokedTokenService _revokedTokenService;
        public AccountController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager,
            Serilog.ILogger logger, IHttpContextProvider httpContextProvider, IMapper mapper, IAuthService authService, IUserService userService, IEmailSender emailSender, IConfiguration configuration, IEmployeeService employeeService, IRoleMenuRepository roleMenuRepository, IRevokedTokenService revokedTokenService)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
            _authService = authService;
            _userService = userService;
            _logger = logger;
            _httpContextProvider = httpContextProvider;
            _mapper = mapper;
            _emailSender = emailSender;
            _configuration = configuration;
            _employeeService = employeeService;
            _roleMenuRepository = roleMenuRepository;
            _revokedTokenService = revokedTokenService;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            try
            {
                var credentials = new LoginDTO
                {
                    Email = model.Email,
                    Password = model.Password,
                };
                return Ok(await _authService.Login(credentials));
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Error while login ", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Error while login ", ex);
               return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Invalid login credentials." } });
            }
        }

        [HttpPost("register")]
        [HasPermission(VEMSAction.Create, VEMSResource.Accounts)]
        public async Task<IActionResult> RegisterEmployee([FromForm] RegisterEmployeeDto dto)
        {

            List<string> errors = new List<string>();
            var validRoles = _roleMenuRepository.GetValidRoles();
            var loggedInUserId = User.FindFirst("id")?.Value;
            var role = await roleManager.FindByIdAsync(dto.RoleId);
            if (role == null)
            {
                errors.Add($"Role  is invalid.");
            }
            if (dto.JoiningDate == default(DateOnly))
            {
                return BadRequest(new ApiResponse(null, new List<string> { "Joining Date is required." }, HttpStatusCode.BadRequest));
            }
            if (dto.ReviewDate == default(DateOnly))
            {
                return BadRequest(new ApiResponse(null, new List<string> { "Review Date is required." }, HttpStatusCode.BadRequest));
            }
            if (dto.ReviewDate < DateOnly.FromDateTime(DateTime.Now))
            {
                return BadRequest(new ApiResponse(null, new List<string> { "Review Date cannot be in the past." }, HttpStatusCode.BadRequest));
            }
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            try
            {
                await _employeeService.RegisterEmployeeAsync(dto, errors, loggedInUserId);
                if (errors.Count > 0)
                {
                    return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
                }
                return Ok(new ApiResponse(null, null, HttpStatusCode.OK));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
        }

        [AllowAnonymous]
        [HttpPost("verify-forgot-pass-token")]
        public async Task<IActionResult> ResetPasswordViaEmail([FromBody] VerifyResetPasswordTokenRequestDto requestDto)
        {
            try
            {
                var user = await userManager.FindByEmailAsync(requestDto.Email);
                if (user == null)
                {
                    return NotFound(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Errors = new List<string> { "User not found." }
                    });
                }
                if (user.HasTempPasswordChanged == false)
                {
                    return BadRequest(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Errors = new List<string> { "You need to reset the temporary password first, Please check your mail." }
                    });
                }
                if (user.PasswordResetToken != requestDto.Token)
                {
                    return BadRequest(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Errors = new List<string> { "Invalid or expired token." }
                    });
                }
                if (user.PasswordResetTokenSentAt.AddHours(24) < DateTimeOffset.UtcNow)
                {
                    return BadRequest(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Errors = new List<string> { "Token expired." }
                    });
                }
                return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK });
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Errors = new List<string> { "Failed to reset password." }
                });
            }
        }

        [AllowAnonymous]
        [HttpPost("reset-password-via-mail")]
        public async Task<IActionResult> ResetPasswordViaEmail([FromBody] ResetPasswordViaEmailRequestDto viaEmailRequestDto)
        {
            try
            {
                var user = await userManager.FindByEmailAsync(viaEmailRequestDto.Email);
                if (user == null)
                {
                    return NotFound(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Errors = new List<string> { "User not found." }
                    });
                }
                if (user.HasTempPasswordChanged == false)
                {
                    return BadRequest(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Errors = new List<string> { "You need to reset the temporary password first, Please check your mail." }
                    });
                }
                if (user.PasswordResetToken != viaEmailRequestDto.Token)
                {
                    return BadRequest(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Errors = new List<string> { "Invalid or expired token." }
                    });
                }
                if (user.PasswordResetTokenSentAt.AddHours(24) < DateTimeOffset.UtcNow)
                {
                    return BadRequest(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Errors = new List<string> { "Token expired." }
                    });
                }
                var validations = ValidatePassword(viaEmailRequestDto.NewPassword);
                if (validations.Any())
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Errors = validations
                    });
                }
                var result = await userManager.RemovePasswordAsync(user);
                if (!result.Succeeded)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                    {
                        StatusCode = HttpStatusCode.InternalServerError,
                        Errors = result.Errors.Select(e => e.Description).ToList()
                    });
                }
                await userManager.AddPasswordAsync(user, viaEmailRequestDto.NewPassword);
                user.PasswordResetToken = null;
                await userManager.UpdateAsync(user);
                return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = "Password reset successfully." });
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Errors = new List<string> { "Failed to reset password." }
                });
            }
        }

        [AllowAnonymous]
        [HttpPost("request-forgot-password-mail")]
        public async Task<IActionResult> RequestForgotPasswordMail([FromBody] ForgetPasswordRequestDto forgotPasswordRequest)
        {
            try
            {
                var user = await userManager.FindByEmailAsync(forgotPasswordRequest.Email);
                if (user == null)
                {
                    return NotFound(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Errors = new List<string> { "User not found." }
                    });
                }
                if (user.HasTempPasswordChanged == false)
                {
                    return BadRequest(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Errors = new List<string> { "You need to reset the temporary password first, Please check your mail." }
                    });
                }
                var token = await userManager.GeneratePasswordResetTokenAsync(user);
                user.PasswordResetToken = token;
                user.PasswordResetTokenSentAt = DateTimeOffset.UtcNow;
                await userManager.UpdateAsync(user);
                var subject = "Reset Your Password";
                var body = $@"
                   <html>
                   <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 40px;'>
                     <div style='max-width: 800px; margin: 0 auto; padding: 40px; background-color: #ffffff; border: 1px solid #ddd; border-radius: 8px;'>
                       <h1 style='color: #333; font-size: 32px; margin-bottom: 20px;'>Hello, Use </h1>
                       <p style='font-size: 20px; color: #555; line-height: 1.6;'>We got an information that you forgot your password.</p>
                       <p style='font-size: 20px; color: #555; line-height: 1.6;'>To set your password and access your account, please click the button below:</p>
                       <p style='text-align: center; margin-top: 30px; margin-bottom: 40px;'>
                         <a href='{forgotPasswordRequest.ClientUrl ?? _configuration["EmailSettings:FrontEndApplicationUrl"]}?token={user.PasswordResetToken}' 
                            style='display: inline-block; padding: 18px 30px; font-size: 24px; color: #fff; background-color: #007bff; text-decoration: none; border-radius: 6px; font-weight: bold;'>
                            Set Your Password and Log In
                         </a>
                       </p>
                       <p style='font-size: 18px; color: #555; line-height: 1.6;'>If the button doesn't work, copy and paste the following URL into your browser:</p>
                       <p style='font-size: 16px; color: #777; overflow-wrap: break-word;'>{forgotPasswordRequest.ClientUrl ?? _configuration["EmailSettings:FrontEndApplicationUrl"]}?token={user.PasswordResetToken}&Id={user.Id}</p>
                       <p style='font-size: 20px; color: #555; line-height: 1.6;'>If you didn’t create this account, please ignore this email.</p>
                       <p style='font-size: 20px; color: #555; line-height: 1.6;'>Thank you for joining us!</p>
                       <p style='font-size: 20px; color: #555; line-height: 1.6;'>Best Regards,<br/><strong>Vertex Special Technologies</strong></p>
                     </div>
                   </body>
                   </html>";
                var message = new Message(new List<string> { forgotPasswordRequest.Email }, subject, body, null);
                _ = Task.Run(() => _emailSender.SendEmailAsync(message));
                return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = "Mail Sent Successfully." });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Errors = new List<string> { "Failed to send email." }
                });
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("change-temp-password")]
        public async Task<IActionResult> ChangeTempPassword([FromBody] TempPasswordChangeDto model)
        {
            try
            {
                var user = await userManager.FindByIdAsync(model.UserId);
                if (user == null)
                {
                    return NotFound(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Errors = new List<string> { "User not found." }
                    });
                }
                if (user.HasTempPasswordChanged == true)
                {
                    return BadRequest(new ApiResponse { Errors = new List<string> { "You have already changed your temporary password" } });
                }
                if (user.PasswordResetToken != model.Token)
                {
                    return BadRequest(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Errors = new List<string> { "Invalid or expired token." }
                    });
                }


                var validations = ValidatePassword(model.NewPassword);
                if (validations.Any())
                {
                    return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Errors = validations
                    });
                }

                var result = await userManager.RemovePasswordAsync(user);
                if (!result.Succeeded)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                    {
                        StatusCode = HttpStatusCode.InternalServerError,
                        Errors = result.Errors.Select(e => e.Description).ToList()
                    });
                }
                user.HasTempPasswordChanged = true;
                await userManager.UpdateAsync(user);
                result = await userManager.AddPasswordAsync(user, model.NewPassword);
                if (!result.Succeeded)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                    {
                        StatusCode = HttpStatusCode.InternalServerError,
                        Errors = result.Errors.Select(e => e.Description).ToList()
                    });
                }

                return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = "Password changed successfully." });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Errors = new List<string> { "Failed to change password." }
                });
            }
        }
        [Authorize]
        [HttpGet("allEmp")]
        public async Task<IActionResult> GetAllEmployees()
        {

            var employees = await _employeeService.GetEmployeeDropDownAsync();
            return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = employees });
        }
        [Authorize(Roles = "SuperAdmin, Admin, Manager, HR")]
        [HttpGet("employees")]
        public async Task<IActionResult> ViewEmployees([FromQuery] QueryParamsRequestDto dto)
        {
            // Await the task to get the result

            var employees = await _employeeService.GetEmployees(filterQuery: dto.FilterQuery, pageSize: dto.PageSize!.Value, pageCount: dto.PageCount!.Value);
            return Ok(new ApiResponse()
            {
                Data = new Dictionary<string, object>()
                {
                    { "count", employees.TotalCount},
                    { "employees", employees.Employees }
                },
                StatusCode = HttpStatusCode.OK
            });
        }
        [Authorize]
        [HttpGet("employee-details-by-id")]
        public async Task<IActionResult> GetEmployeeDetails(int? id)
        {
            var loggedInUserId = User.FindFirst("id")?.Value;
            var employeeId = await _employeeService.GetEmployeeIdByUserId(loggedInUserId);
            var errors = new List<string>();
            var response = await _employeeService.GetEmployeeDetailsAsync(id ?? employeeId, errors);
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }

            return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = response });
        }

        [Authorize(Roles = "SuperAdmin, HR")]
        [HttpPost]
        [Route("update-role")]
        public async Task<IActionResult> UpdateUserRole(string userId, string newRole)
        {
            var roles = UserRoles.GetAllRoles();
            if (!roles.Contains(newRole))
            {
                return BadRequest(new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Invalid role provided." } });
            }

            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new ApiResponse { StatusCode = HttpStatusCode.NotFound, Errors = new List<string> { "User not found." } });
            }

            var existingRoles = await userManager.GetRolesAsync(user);
            var result = await userManager.RemoveFromRolesAsync(user, existingRoles);
            if (!result.Succeeded)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse { StatusCode = HttpStatusCode.InternalServerError, Errors = new List<string> { "Failed to update user role." } });
            }

            if (!await roleManager.RoleExistsAsync(newRole))
            {
                await roleManager.CreateAsync(new IdentityRole(newRole));
            }

            if (await roleManager.RoleExistsAsync(newRole))
            {
                result = await userManager.AddToRoleAsync(user, newRole);
            }
            if (!result.Succeeded)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse { StatusCode = HttpStatusCode.InternalServerError, Errors = new List<string> { "Failed to update user role." } });
            }

            return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = "User role updated successfully." });
        }

        [HttpPatch("update-user")]
        [Authorize]
        [HasPermission(VEMSAction.Update, VEMSResource.Accounts)]
        public async Task<IActionResult> UpdateUser([FromBody] HRUpdateEmployeeDto model)
        {
            var errors = new List<string>();
            var loggedInUserId = User.FindFirst("id")?.Value;
            await _employeeService.UpdateEmployeeAsync(model, errors, loggedInUserId);
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = "User Updated Successfully." });
        }

        [HttpPut]
        [Route("update-my-details")]
        [Authorize]
        public async Task<IActionResult> UpdateMydetails([FromForm] SelfUpdateDTO model)
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                await _employeeService.UpdateMyDetails(model, loggedInUserId);
                return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = "Details Updated Successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpDelete]
        [Route("delete-files")]
        [Authorize]
        public async Task<IActionResult> DeleteFile(EmployeeFileType employeeFile)
        {
            try
            {
                var loggedInUserId = User.FindFirst("id")?.Value;
                await _employeeService.DeleteEmployeeFile(employeeFile, loggedInUserId);
                return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = "File Deleted Successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HttpDelete("delete-user")]
        [Authorize(Roles = "SuperAdmin, Admin, Manager, HR")]
        public async Task<IActionResult> DeleteUser([FromQuery] string id)
        {
            List<string> errors = new List<string>();
            await _employeeService.DeleteEmployeeAsync(id, errors);
            if (errors.Count > 0)
            {
                return BadRequest(new ApiResponse(null, errors, HttpStatusCode.BadRequest));
            }
            return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = "User deleted successfully." });
        }
        [HttpGet("user-details")]
        [Authorize]
        public async Task<IActionResult> UserDetails()
        {
            var userId = _httpContextProvider.GetCurrentUserId();
            var userDetails = await userManager.FindByIdAsync(userId);
            var userRoles = await userManager.GetRolesAsync(userDetails);
            return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = new UserDetailResponse { FullName = userDetails.FullName, Email = userDetails.Email, Role = userRoles.FirstOrDefault() } });
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto model)
        {
            var errors = new List<string>();
            var userId = _httpContextProvider.GetCurrentUserId();
            var user = await userManager.FindByIdAsync(userId);
            var validations = ValidatePassword(model.Password);
            if (validations.Any())
            {
                errors.AddRange(validations);
            }
            if (errors.Count > 0)
            {
                return StatusCode(400, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Data = null, Errors = errors });
            }

            if (user != null)
            {
                if (await userManager.CheckPasswordAsync(user, model.OldPassword))
                {
                    await userManager.RemovePasswordAsync(user);
                    await userManager.AddPasswordAsync(user, model.Password);
                    return Ok(new ApiResponse
                    {
                        StatusCode = HttpStatusCode.OK,
                        Data = "Password changed successfully.",
                        Errors = null
                    });
                }
                return StatusCode(400, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Data = null, Errors = new List<string> { "Old password doesnot match." } });
            }
            return StatusCode(400, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Data = null, Errors = new List<string> { "User not found." } });
        }

        private List<string> ValidatePassword(string password)
        {
            var errors = new List<string>();
            if (!password.IsLengthGreaterThan(7))
            {
                errors.Add("At least 8 characters required for Password.");
            }
            if (!password.ContainsSpecialCharacter())
            {
                errors.Add("At least one special character is required.");
            }
            if (!password.ContainsDigit())
            {
                errors.Add("At least one numeric character is required.");
            }
            if (!password.ContainsUppercaseLetter())
            {
                errors.Add("At least one uppercase letter is required.");
            }
            if (!password.ContainsLowercaseLetter())
            {
                errors.Add("At least one lowercase letter is required.");
            }
            var error = string.Join(", ", errors);
            if (error != null && error != "")
            {
                errors.Clear();
                errors.Add(error!);
            }
            return errors;
        }

        [HttpGet("Id")]
        [Authorize(Roles = "Admin, SuperAdmin")]
        public async Task<IActionResult> GetById(string id)
        {
            var response = await _userService.GetById(id);
            if (response == null || string.IsNullOrEmpty(response.Id))
            {
                return NotFound(new ApiResponse { StatusCode = HttpStatusCode.NotFound, Data = null, Errors = new List<string> { "User not found." } });
            }
            else
            {
                return Ok(new ApiResponse() { Data = _mapper.Map<UserDto>(response) });
            }
        }
        [HttpPut("Id")]
        public async Task<IActionResult> Register([FromBody] UpdateUserDetailsDto model)
        {
            var errors = new List<string>();
            var user = await userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new ApiResponse() { StatusCode = HttpStatusCode.NotFound, Errors = new List<string> { "User not found!" } });
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Designation = model.Designation;
            user.ManagerId = model.ManagerId;

            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = updateResult.Errors.Select(e => e.Description).ToList() });
            }

            var currentRoles = await userManager.GetRolesAsync(user);
            if (!currentRoles.Contains(model.Role))
            {
                await userManager.RemoveFromRolesAsync(user, currentRoles);
                await userManager.AddToRoleAsync(user, model.Role);
            }

            return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = "User Updated Successfully." });
        }
        [Authorize]
        [HttpGet("roles")]
        public IActionResult GetRoles()
        {
            var roles = roleManager.Roles.Select(role => new
            {
                Id = role.Id,
                Name = role.Name
            }).ToList();

            return Ok(new ApiResponse { StatusCode = HttpStatusCode.OK, Data = roles, Errors = null });
        }
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> RevokeToken()
        {
            // Extract the token from the Authorization header
            var authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return BadRequest("Token not provided.");
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var expiresAt = jwtToken.ValidTo;

            var revokedToken = new RevokedTokenDto
            {
                Token = token,
                RevokedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt
            };

            await _revokedTokenService.SaveRevokedToken(revokedToken);
            return Ok("Token revoked successfully.");
        }

        [HasPermission(VEMSAction.Delete, VEMSResource.Accounts)]
        [HttpPost("Employee-Offboarding")]
        public async Task<IActionResult> EmployeeOffboarding([Required] int employeeId)
        {
            try
            {
                var result = await _employeeService.EmployeeOffBoarding(employeeId);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HasPermission(VEMSAction.Delete, VEMSResource.Accounts)]
        [HttpGet("UnreturnedAssets")]

        public async Task<IActionResult> UnreturnedAssets([Required] int employeeId)
        {
            try
            {
                var result = await _employeeService.GetUnreturnedAssets(employeeId);
                return Ok(new ApiResponse(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        [HasPermission(VEMSAction.Delete, VEMSResource.Accounts)]
        [HttpGet("Off-BoardedEmployees")]

        public async Task<IActionResult> OffBoardedEmployees(int? EmployeeId, [FromQuery] BaseFilter baseFilter)
        {
            var pagedEmployeeDetails = await _employeeService.GetOffBoardedEmployees(EmployeeId, baseFilter);
            var responses = _mapper.Map<List<OffBoardedEmployeeDTO>>(pagedEmployeeDetails.Items);
            return Ok(new ApiResponse() { Data = new PagedList<OffBoardedEmployeeDTO>(responses, pagedEmployeeDetails.TotalCount, pagedEmployeeDetails.CurrentPage, pagedEmployeeDetails.PageSize) });
        }
        [HttpGet("bulk-add-employee-template")]
        public IActionResult DownloadBulkAddEmployeeTemplate()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Employee", "BulkAddEmployeeTemplate.xlsx");

            if (!System.IO.File.Exists(filePath))
                return NotFound("File not found.");

            var bytes = System.IO.File.ReadAllBytes(filePath);
            return File(bytes,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "MyData.xlsx");
        }
        [Authorize]
        [HttpPost("bulk-add-employee")]
        public async Task<IActionResult> BulkAddEmployee([FromForm] BulkAddEmployeeRequestDto requestDto)
        {
            List<string> errors = new List<string>();
            try
            {
                var userId = _httpContextProvider.GetCurrentUserId();
                await _employeeService.BulkAddEmployee(requestDto, errors, userId);
                return Ok(new ApiResponse(null, errors, HttpStatusCode.OK));
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Errors = new List<string> { e.Message }
                });
            }
        }
    }
}
