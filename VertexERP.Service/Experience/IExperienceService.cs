using VertexERP.Domain.Response;

namespace VertexERP.Service.Experience
{
    public interface IExperienceService
    {
        Task<ExperienceDTO> GetById(int id);
        Task<List<ExperienceDTO>> GetAll();
        Task<string> CreateOrEdit(ExperienceDTO dto, string loggedInUserId);
        Task<string> Delete(int Id);
    }
}