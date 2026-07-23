namespace VertexERP.Service.HolidayAllocations
{
    public class HolidayAndOfficeEventResponse
    {
        public DateOnly Date { get; set; }
        public List<EventType> HolidayAndOfficeEventTypes { get; set; }
    }

    public class EventType
    {
        public string? Title { get; set; }
        public string Type { get; set; }
        public string? Remarks { get; set; }

    }
}
