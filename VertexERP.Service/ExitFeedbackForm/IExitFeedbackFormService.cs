namespace VertexERP.Service.ExitFeedbackForm
{
    public interface IExitFeedbackFormService
    {
        Task<string> CreateOrEditExitForm(List<CreateExitFormDTO> dto, string loggedInUserId);
        Task<List<ViewExitFormDTO>> GetExitFormDetails(string loggedInUserId);
        Task SendExitForm(int resignationId);
        Task<string> FillFeedbackForm(List<FillExitFormDTO> dto, string loggedInUserId);
        Task<List<FilledFeedbackDTO>> GetFilledExitFormDetail(int employeeId, string loggedInUserId);
    }
}