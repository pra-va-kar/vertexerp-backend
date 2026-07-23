namespace VertexERP.Service.HolidayAllocations
{
    public interface IHolidayAllocationService
    {
        Task<List<HolidayAndOfficeEventResponse>> GetHolidayAllocationsAndOfficeEvents();
        Task AddHolidayAllocation(List<HolidayAllocationDto> holidayAllocations, List<string> errors); 
        Task DeleteHolidayAllocation(DateOnly date, List<string> errors);
        Task UpdateHolidayAllocation(HolidayAllocationUpdateDto dto, List<string> errors);
    }
}
