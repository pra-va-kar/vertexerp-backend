using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.User
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IAssetRequestRepository _assetRequestRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(IUserRepository userRepository, IHttpContextProvider httpContextProvider, IAssetRequestRepository assetRequestRepository, UserManager<ApplicationUser> userManager)
        {
            _userRepository = userRepository;
            _httpContextProvider = httpContextProvider;
            _assetRequestRepository = assetRequestRepository;
            _userManager = userManager;
        }

        public async Task<PagedList<Domain.Entities.ApplicationUser>> FilterUser(BaseFilter filter)
        {
            var users = await _userRepository.FindByCondition(x => x.IsActive == true && x.Email != "contact@vertexspecial.com");
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                users = users.Where(x => x.UserName.ToLower().Contains(filter.SearchTerm.ToLower()) || x.Designation.ToLower().Contains(filter.SearchTerm.ToLower()));
            }
            int recordsTotal = users.Count();
            var filteredData = users.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).OrderBy(x=> x.FullName).ToList();

            return new PagedList<Domain.Entities.ApplicationUser>(filteredData, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task DisableUser(string id)
        {
            var user = (await _userRepository.FindByCondition(x => x.Id == id)).FirstOrDefault();
            if (user == null)
            {
                throw new ValidationException("User not found.");
            }
            if (!user.IsActive)
            {
                throw new ValidationException("User is already Disabled.");
            }
            var assignedAsset = (await _assetRequestRepository.FindByCondition(x => x.RequestedBy == id && (x.Status == Domain.Enum.AssetRequestStatus.Approved ))).ToList();
            if (assignedAsset.Count>0)
            {
                throw new ValidationException("Asset assigned user cannot be delete");
            }
            user.IsActive = false;
            await _userRepository.Update(user);
            await _userRepository.SaveChanges();
        }

        public async Task<UserDto> GetById(string id)
        {
            var user = (await _userRepository.FindByCondition(x => x.Id == id)).FirstOrDefault();
            var manager = await _userManager.FindByIdAsync(user.ManagerId);
            if (user != null)
            {
                return new UserDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    Email = user.Email,
                    Designation = user.Designation,
                    ManagerId = user.ManagerId,
                    ManagerName = manager.FullName,
                    Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault(),
                };
            }
            return new UserDto();
        }
        public async Task<int> GetAllUserCount()
        {
            var users = (await _userRepository.FindByCondition(x => x.IsActive == true)).Count();
            return users;
        }
    }
}
