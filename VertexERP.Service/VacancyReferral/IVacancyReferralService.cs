using VertexERP.Domain.Response;

namespace VertexERP.Service.VacancyReferral
{
    public interface IVacancyReferralService
    {
        Task<List<VacancyReferralResponse>> GetById(int vacancyId, List<string> errors, string loggedInUserId);
        Task<string> CreateOrEdit(VacancyReferralDTO dto, string loggedInUserId);
        Task ViewReferral(int referralId, List<string> errors);
    }
}