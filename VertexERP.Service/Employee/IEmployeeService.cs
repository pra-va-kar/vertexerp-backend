using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;

namespace VertexERP.Service.EmployeeService
{
    public interface IEmployeeService
    {
        Task RegisterEmployeeAsync(RegisterEmployeeDto dto, List<string> errors, string loggedInUserId);

        Task UpdateEmployeeAsync(HRUpdateEmployeeDto dto, List<string> errors, string loggedInUserId);   

        Task DeleteEmployeeAsync(string id, List<string> errors);
        Task<EmployeeDetailResponseDto> GetEmployees(
        string filterQuery = null,
        int pageSize = 10,
        int pageCount = 1
           );

        Task<EmployeeDetailedDto> GetEmployeeDetailsAsync(int id, List<string> errors);
        Task<List<EmployeeDropDownDto>> GetEmployeeDropDownAsync();
        Task<int> GetEmployeeIdByUserId(string userId);
        Task<string> EmployeeOffBoarding(int employeeId);
        Task<List<UnreturnedAssetsDTO>> GetUnreturnedAssets(int employeeId);
        Task<PagedList<OffBoardedEmployeeDTO>> GetOffBoardedEmployees(int? employeeId, BaseFilter filter);
        Task UpdateMyDetails(SelfUpdateDTO updateDTO, string loggedInUserId);
        Task DeleteEmployeeFile(EmployeeFileType fileType, string loggedInUserId);

        Task BulkAddEmployee(BulkAddEmployeeRequestDto requestDto, List<string> errors, string loggedInUserId);
    }
}
