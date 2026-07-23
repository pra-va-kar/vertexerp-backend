using VertexERP.Domain.Enum;

namespace VertexERP.Service.Interview
{
    public interface IInterviewService
    {
        Task<string> AssignInterviewer(int vacancyId, int employeeId);
        Task<string> CreateOrEdit(InterviewDTO interviewDTO, string loggedInUserId);
        Task<InterviewEvaluationResponseDTO> GetInterviewEvaluationDetails(int id);
        Task<List<InterviewCriteriaCategoryDTO>> GetInterviewCrtieria();
        Task<List<InterviewEvaluationDTO>> GetInterviewedApplicants(int vacancyId);
    }
}