using VertexERP.Domain.Response;

namespace VertexERP.Service.Announcement
{
    public interface IAnnouncementService
    {
        Task<AnnouncementResponse> GetById(int id);
        Task<PagedList<AnnouncementResponse>> FilterAnnouncement(BaseFilter filter);
        Task<string> CreateOrEdit(AddEditAnnouncementDTO addEdit, string loggedInUserId);
        Task<string> Delete(int Id);
        Task<List<AnnouncementResponse>> GetActiveAnnouncements(DateOnly? fromDate);
    }
}