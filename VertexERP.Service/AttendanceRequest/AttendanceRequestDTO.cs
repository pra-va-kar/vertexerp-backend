using System.ComponentModel.DataAnnotations;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.AttendanceRequest
{
    public class AttendanceRequestDTO
    {
        public int? AttendanceRequestId { get; set; }
        public DateOnly Date {  get; set; }
        public TimeOnly PunchInTime { get; set; }
        public TimeOnly PunchOutTime { get; set; }
        public string? Reason { get; set; }
    }
    public class AttendanceRequestResponse
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly PunchInTime { get; set; }
        public TimeOnly PunchOutTime { get; set; }
        public string? Reason { get; set; }
        public AttendanceAdjustmentStatus Status { get; set; }
        public string? StatusName { get; set; }
        public int? ApproverId { get; set; }
        public string? ApproverName { get; set; }
        public string? ApprovalRemarks { get; set; }
    }

    public class AttendanceRequestApprovalDTO
    {
        [Required]
        public int AttendanceRequestId { get; set; }
        [Required]
        public AttendanceAdjustmentStatus Status { get; set; }
        public DateOnly? Date { get; set; }
        public TimeOnly? PunchInTime { get; set; }
        public TimeOnly? PunchOutTime { get; set; }
        public string? Remarks { get; set; }
    }
}
