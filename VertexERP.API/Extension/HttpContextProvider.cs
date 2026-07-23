using VertexERP.Common.Response;
using Microsoft.AspNetCore.SignalR;

namespace VertexERP.API.Extension
{
    public class HttpContextProvider : IHttpContextProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpContextProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetCurrentUserId()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(CustomClaimsType.Id)?.Value;

            return userId;
        }
    }
    public static class HttpContextExtensions
    {
        public static string GetCurrentUserId(this IUserIdProvider userIdProvider)
        {
            return userIdProvider.GetCurrentUserId();
        }
    }
}
