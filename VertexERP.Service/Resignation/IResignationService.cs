using VertexERP.Domain.Response;

namespace VertexERP.Service.Resignation
{
    public interface IResignationService
    {
        Task<string> InitiateResignation(AddResignationDTO dto, string loggedInUserId);
        Task<PagedList<ViewResignationDetailDTO>> MyApprovals(BaseFilter filter, bool isOngoing, string loggedInUserId);
        Task<string> ResignationRequestApproval(ResignationApprovalDTO dto, string loggedInUserId);
    }
}