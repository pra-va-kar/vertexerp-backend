using VertexERP.Domain.Response;

namespace VertexERP.Service.Department
{
    public interface IDepartmentService
    {
        Task<DepartmentResponse> GetById(int id);
        Task<PagedList<DepartmentResponse>> FilterDepartment(BaseFilter filter);
        Task<string> Create(DepartmentDTO departmentDTO, string loggedInUserId);
        Task<DepartmentResponse> Update(DepartmentResponse dto, string loggedInUserId);
        Task<string> Delete(int Id, string loggedInUserId);
    }
}