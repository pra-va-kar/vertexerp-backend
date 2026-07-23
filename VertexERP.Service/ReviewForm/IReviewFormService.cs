using VertexERP.Domain.Enum;

namespace VertexERP.Service.ReviewForm
{
    public interface IReviewFormService
    {
        Task<string> CreateOrEditReviewForm(FormStatus formStatus, ReviewFormCreationDTO reviewForm, string loggedInUserId);
        Task<List<FormDTO>> GetForms(FormStatus formStatus);
        Task<string> Delete(string formName);
    }
}