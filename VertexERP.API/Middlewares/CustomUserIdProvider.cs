using Microsoft.AspNetCore.SignalR;

namespace VertexERP.API.Middlewares
{
    public class CustomUserIdProvider : IUserIdProvider
    {
        public string GetUserId(HubConnectionContext connection)
        {
            return connection.User?.FindFirst("Id")?.Value;
        }
    }
}
