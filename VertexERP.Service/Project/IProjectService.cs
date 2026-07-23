using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;

namespace VertexERP.Service.Project
{
    public interface IProjectService
    {
        Task<PagedList<ProjectServiceDto>> FilterProject(BaseFilter filter, ProjectStatus? projectStatus);
        Task<ProjectServiceDto> GetById(int id);
        Task<string> CreateOrEditProject(ProjectServiceDto project, string loggedInUserId);
        Task<string> DeleteProject(int id, string remarks,string loggedInUserId);
    }
}
