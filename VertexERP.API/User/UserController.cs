using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;
using VertexERP.Service.AssetRequest;
using VertexERP.Service.EmailService;
using VertexERP.Service.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace VertexERP.API.User
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IAssetRequestService _assetRequestService;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;

        public UserController(Serilog.ILogger logger,
            IHttpContextProvider httpContextProvider,
            IMapper mapper,
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            IAssetRequestService assetRequestService,
            IEmailSender emailSender, IConfiguration configuration)
        {
            _logger = logger;
            _httpContextProvider = httpContextProvider;
            _mapper = mapper;
            _userService = userService;
            this.userManager = userManager;
            _assetRequestService = assetRequestService;
            _emailSender = emailSender;
            _configuration = configuration;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var pagedUsers = await _userService.FilterUser(filter);
            var users = new List<UserDto>();
            foreach (var user in pagedUsers.Items)
            {
                var u = _mapper.Map<UserDto>(user);
                u.Role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
                u.ManagerName = (await userManager.FindByIdAsync(user?.ManagerId ?? ""))?.FullName;
                users.Add(u);
            }
            return Ok(new ApiResponse() { Data = new PagedList<UserDto>(users, pagedUsers.TotalCount, pagedUsers.CurrentPage, pagedUsers.PageSize) });
        }

        [HttpDelete]
        [Authorize(Roles = "SuperAdmin, CEO, Director, Admin")]
        public async Task<IActionResult> Disable(string id)
        {
            try
            {
                await _userService.DisableUser(id);
                return Ok(new ApiResponse() { Data = "User Disabled successfully." });

            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Error while disabling user ", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Error while disable user ", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Failed to disable user." } });
            }
        }

        [HttpGet("inventory-assignment-report")]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter, [FromQuery] string? userId = null, [FromQuery] int? status = null)
        {
            var response = await _assetRequestService.UserWiseInventoryAssignmentReport(filter, userId, status);
            var result = _mapper.Map<List<InventoryAssignmentReportResponseDto>>(response.Items);
            return Ok(new ApiResponse() { Data = new PagedList<InventoryAssignmentReportResponseDto>(result, response.TotalCount, response.CurrentPage, response.PageSize) });
        }

        [HttpPost("reset-password")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> ResetPassword(string id)
        {
            var errors = new List<string>();
            try
            {
                var user = await userManager.FindByIdAsync(id);
                var email = user.Email;
                var adminId = _httpContextProvider.GetCurrentUserId();
                var admin = await userManager.FindByIdAsync(adminId);

                if (user == null)
                {
                    errors.Add("User not found.");
                    return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                }

                var newPassword = GenerateRandomPassword();

                var removePasswordResult = await userManager.RemovePasswordAsync(user);
                if (!removePasswordResult.Succeeded)
                {
                    errors.AddRange(removePasswordResult.Errors.Select(error => error.Description));
                    return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                }

                var addPasswordResult = await userManager.AddPasswordAsync(user, newPassword);
                if (!addPasswordResult.Succeeded)
                {
                    errors.AddRange(addPasswordResult.Errors.Select(error => error.Description));
                    return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                }
                _ = Task.Run(() => PasswordResetEmail(user.FullName, admin.UserName, email, newPassword));
                return Ok(new ApiResponse() { Data = "Password updated successfully." });
            }
            catch (ValidationException ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse() { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse() { StatusCode = HttpStatusCode.InternalServerError, Errors = new List<string> { ex.Message } });
            }
        }
        [HttpPost("user-count")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> TotalUserCount()
        {
            int count = await _userService.GetAllUserCount();
            return Ok(new ApiResponse(count));
        }
        private string GenerateRandomPassword()
        {
            const int length = 8;
            const string upperCaseChars = "ABCDEFGHJKLMNOPQRSTUVWXYZ";
            const string lowerCaseChars = "abcdefghijklmnopqrstuvwxyz";
            const string digitChars = "0123456789";
            const string specialChars = "!@$?_-#%*";
            const string allChars = upperCaseChars + lowerCaseChars + digitChars + specialChars;

            var random = new Random();
            var password = new char[length];

            password[0] = upperCaseChars[random.Next(upperCaseChars.Length)];
            password[1] = lowerCaseChars[random.Next(lowerCaseChars.Length)];
            password[2] = digitChars[random.Next(digitChars.Length)];
            password[3] = specialChars[random.Next(specialChars.Length)];

            for (int i = 4; i < length; i++)
            {
                password[i] = allChars[random.Next(allChars.Length)];
            }

            return new string(password.OrderBy(x => random.Next()).ToArray());
        }

        private async Task PasswordResetEmail(string user, string admin, string email, string password)
        {
            var subject = "Password Change Notification";
            var body = $@"
            <html>
            <body>
                <p>Dear {user},</p>
                <p>This is to inform you that your password has been changed successfully.</p>
                <p>Your updated password is :{password}</p>
                <p><a href='{_configuration["EmailSettings:FrontEndApplicationUrl"]}'>Click here to login</a></p>
                <p>Best regards,</p>
                <p>{admin}</p>
            </body>
            </html>";
            var message = new Message(new List<string> { email }, subject, body, null);

            await _emailSender.SendEmailAsync(message);
        }
    }
}
