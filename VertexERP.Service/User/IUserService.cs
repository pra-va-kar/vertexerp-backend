using VertexERP.Domain.Response;

namespace VertexERP.Service.User
{
    public interface IUserService
    {
        Task<PagedList<Domain.Entities.ApplicationUser>> FilterUser(BaseFilter filter);
        Task DisableUser(string id);

        Task<UserDto> GetById(string id);
        Task<int> GetAllUserCount();
    }
}
