using VertexERP.Domain.Enum;

namespace VertexERP.Service.EmployeeLeaveRequest
{
    public class EmployeeLeaveResponseDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? Subject { get; set; }
        public string? EmployeeName { get; set; }
        public string? LeaveReason { get; set; }
        public int LeaveTypeId { get; set; }
        public string? LeaveTypeName { get; set; }
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public string StatusName => Status.ToString();
        public bool? IsHalfDay { get; set; }
        public HalfDayType? HalfDayShift { get; set; }
        public string? HalfDayShiftName { get; set; }
        public decimal TotalDays { get; set; }
        public int? ApproverId { get; set; }
        public string? ApproverName { get; set; }
        public string? AttachmentUrl { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public virtual ICollection<EmployeeLeaveResponseLogDto> EmployeeLeaveLogs { get; set; }
        public virtual ICollection<EmployeeLeaveDatesResponseDto> EmployeeLeaveDates { get; set; }

        public DateTimeOffset? CreatedOn { get; set; } = DateTimeOffset.Now;
    }
    public class EmployeeLeaveDatesResponseDto
    {
        public DateOnly Date { get; set; }
    }
    public class EmployeeLeaveResponseLogDto
    {
        public int Id { get; set; }
        public int LeaveId { get; set; }
        public int ActionById { get; set; }
        public string? ActionByName { get; set; }
        public LeaveStatus LeaveStatus { get; set; }
        public string? LeaveStatusName => LeaveStatus.ToString();
        public string? Remarks { get; set; }
        public DateTimeOffset? CreatedOn { get; set; } = DateTimeOffset.Now;
    }
    public class LeaveResponseEmployeeId
    {
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string FiscalYear { get; set; }
        public List<LeaveHistory> leaveHistories { get; set; }

    }
    public class LeaveHistory
    {
        public int LeaveTypeId { get; set; }
        public string LeaveTypeName { get; set; }
        public decimal allocatedLeaveDays {  get; set; }
        public decimal remainingLeaveDays { get; set; }
        public decimal TotalNumberOfLeavesTaken { get; set; }
    }
}
