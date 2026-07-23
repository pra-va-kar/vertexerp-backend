namespace VertexERP.Service.LeaveManagement
{
    public class Response
    {
        public int Id { get; set; }
        public string LeaveTypeName { get; set; }
        public int DaysAllocated { get; set; }
    }
    public class LeaveResponse
    {
        public int? Id { get; set; }
        public string FiscalYearName { get; set; }
        public List<Response> LeaveTypes { get; set; }
    }
    public class CreateLeaveAllocationDTO
    {
        public int FiscalYearId { get; set; }
        public List<LeaveAllocationDTO> LeaveAllocations { get; set; }
    }

    public class LeaveAllocationDTO
    {
        public int LeaveTypeId { get; set; }
        public int DaysAllocated { get; set; }
    }
    public class LeaveTypeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
