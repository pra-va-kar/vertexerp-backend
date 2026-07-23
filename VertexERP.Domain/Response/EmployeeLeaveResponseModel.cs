using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Response
{
    public class EmployeeLeaveResponseModel
    {
        public int LeaveId { get; set; }
        public decimal TotalDays { get; set; }
        public string FullName { get; set; }
        public string DepartmentType { get; set; }
        public string LeaveType { get; set; }
        public DateTimeOffset CreatedOn { get; set; }
        public int LeaveStatus { get; set; }
        public string ActionByName { get; set; }
        public int EmployeeId { get; set; }
        public HalfDayType? HalfDayShift { get; set; }
        public string? HalfDayShiftName { get; set; }

    }
}
