using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Service.RoleMenu;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace VertexERP.API.RoleMenu
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoleMenuController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IRoleMenuService _roleMenuService;

        public RoleMenuController(Serilog.ILogger logger,
            IHttpContextProvider httpContextProvider,
            IMapper mapper,
            UserManager<ApplicationUser> userManager,
            IRoleMenuService roleMenuService)
        {
            _logger = logger;
            _httpContextProvider = httpContextProvider;
            _mapper = mapper;
            this.userManager = userManager;
            _roleMenuService = roleMenuService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var id = _httpContextProvider.GetCurrentUserId();
            var user = await userManager.FindByIdAsync(id);
            var role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
            var menuRoles = await _roleMenuService.Find(role);
            return Ok(new ApiResponse() { Data = menuRoles });
        }
    }
}