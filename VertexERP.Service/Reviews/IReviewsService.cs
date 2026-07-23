using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;

namespace VertexERP.Service.Reviews
{
    public interface IReviewsService
    {
        Task<ReviewHistoryDTO> GetReviews(int id, bool isReviewed);
        Task<List<TeamReviewHistoryDTO>> GetTeamReviews(bool isReviewed, string loggedInUserId);
        Task<ReviewQuestionsDTO> GetFormDetails(string formLabel, string loggedInUserId);
        Task<EmployeeReviewResponseDTO> GetFilledReviewDetails(int reviewId, string loggedInUserId);
        Task<string> AddToPending(string type, int employeeId);
        Task<List<EmployeeReviewDTO>> GetEmployeesToBeReviewed();
        Task NotifyEmployeeReviews(List<Domain.Entities.Reviews> responses);
        Task<string> SelfAssessment(int reviewId, EmployeeReviewCriteriaDTO dto, FormSaveStatus formFillStatus, string loggedInUserId, List<string> errors);
        Task<string> SupervisorAssessment(int reviewId, EmployeeReviewCriteriaDTO dto, FormSaveStatus formFillStatus, string loggedInUserId, List<string> errors);
        Task<string> ReviewConfirmation(int reviewId, DateOnly dateOnly, string loggedInUserId);
        Task<PagedList<PagedReviewResponse>> FilterReviews(BaseFilter filter, bool isReviewed);
        Task<string> SendFormToEmployee(int ReviewId, int formId, string loggedInUserId, string redirectionUrl);
        Task<string> ScheduleMeeting(int ReviewId, DateOnly dateOnly, string loggedInUserId, string redirectionUrl);
        Task<List<Domain.Entities.Reviews>> GetEmployeesToBeNotified();
    }
}
