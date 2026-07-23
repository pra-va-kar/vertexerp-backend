using System.ComponentModel.DataAnnotations.Schema;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class AttendanceAdjustmentRequest : EntityBase
    {
        [ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }
        public DateOnly Date {  get; set; }
        public TimeOnly PunchInTime { get; set; }
        public TimeOnly PunchOutTime { get; set; }
        public string? Reason { get; set; }
        [ForeignKey(nameof(Approver))]
        public int? ApproverId { get; set; }
        public string? ApprovalRemarks { get; set; }
        public AttendanceAdjustmentStatus Status { get; set; }
        public virtual Employee Employee { get; set; }
        public virtual Employee Approver { get; set; }
    }
}
