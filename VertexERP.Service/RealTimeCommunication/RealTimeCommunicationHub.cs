using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;

namespace VertexERP.Service.RealTimeCommunication
{
    public class RealTimeCommunicationHub : Hub
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public RealTimeCommunicationHub(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [Authorize]
        public async Task JoinGroup()
        {
            var userId = Context.User.FindFirst("Id")?.Value;

            if (!string.IsNullOrEmpty(userId))
            {
                // Get the user's roles and join role groups
                var user = await _userManager.FindByIdAsync(userId);
                var roles = await _userManager.GetRolesAsync(user);

                foreach (var role in roles)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, role);
                    await Clients.Group(role).SendAsync("ReceiveNotification", $"{userId} {Context.ConnectionId} has joined {role} group.");
                }
            }
        }

        public async Task SendNotificationToUser(string userId, string message)
        {
            await Clients.User(userId).SendAsync("ReceiveNotification", message);
        }

        public async Task SendNotificationToRole(string roleName, string message)
        {
            await Clients.Group(roleName).SendAsync("ReceiveNotification", message);
        }
    }
}
