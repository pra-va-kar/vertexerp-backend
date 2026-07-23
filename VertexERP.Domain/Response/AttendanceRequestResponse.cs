using System.Text.Json.Serialization;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Response
{
    public class FilterAttendanceRequestResponse
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly PunchInTime { get; set; }
        public TimeOnly PunchOutTime { get; set; }
        public string? Reason { get; set; }
        public int? ApproverId { get; set; }
        public string? ApproverName { get; set; }
        public string? ApprovalRemarks { get; set; }
        public AttendanceAdjustmentStatus Status { get; set; }
        public string? StatusName { get; set; }
        //[JsonIgnore]
        //public int TotalCount { get; set; }
    }
}
