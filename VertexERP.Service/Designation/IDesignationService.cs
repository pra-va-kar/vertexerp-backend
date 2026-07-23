using VertexERP.Domain.Response;

namespace VertexERP.Service.Designation
{
    public interface IDesignationService
    {
        Task<DesignationResponse> GetById(int id);
        Task<PagedList<DesignationResponse>> FilterDesignation(BaseFilter filter);
        Task<string> Create(DesignationDTO designationDTO, string loggedInUserId);
        Task<DesignationResponse> Update(DesignationResponse dto, string loggedInUserId);
        Task<string> Delete(int Id, string loggedInUserId);
    }
}