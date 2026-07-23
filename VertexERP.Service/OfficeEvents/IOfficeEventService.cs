namespace VertexERP.Service.OfficeEvents
{
    public interface IOfficeEventService
    {
        Task<List<OfficeEventResponse>> GetOfficeEvents();
        Task AddOrEditOfficeEvent(List<OfficeEventDto> officeEvent, List<string> errors);
        Task DeleteOfficeEvent(DateOnly date, List<string> errors);
    }
}
