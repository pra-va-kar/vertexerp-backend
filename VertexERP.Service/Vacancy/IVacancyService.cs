using VertexERP.Domain.Response;

namespace VertexERP.Service.Vacancy
{
    public interface IVacancyService
    {
        Task<VacancyResponse> GetById(int id);
        Task<PagedList<VacancyResponse>> FilterVacancy(BaseFilter filter, string loggedInUserId);
        Task<string> CreateOrEdit(VacancyDTO dto, string loggedInUserId);
        Task<string> Delete(int Id, string loggedInUserId);
        Task NotifyEndedVacancies(List<VacancyResponse> vacancyResponses);
        Task<List<VacancyResponse>> GetEndingVacancies();
    }
}