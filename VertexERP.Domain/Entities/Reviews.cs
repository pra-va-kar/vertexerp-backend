using System.ComponentModel.DataAnnotations.Schema;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class Reviews : EntityBase
    {
        public decimal TotalScore { get; set; }
        public decimal AvgScoreSelf { get; set; }
        public decimal AvgScoreSupervisor { get; set; }
        public required string Type { get; set; }
        [ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }
        [ForeignKey(nameof(Supervisor))]
        public int SupervisorId { get; set; }
        [ForeignKey(nameof(HR))]
        public int HRId { get; set; }
        public ReviewStatus Status { get; set; }
        public DateOnly? MeetingDate { get; set; }
        [ForeignKey(nameof(Form))]
        public int? FormId { get; set; }
        public FormSaveStatus? FormSaveStatus { get; set; }
        public virtual Employee Employee { get; set; }
        public virtual Employee Supervisor { get; set; }
        public virtual Employee HR { get; set; }
        public virtual Form Form {get; set; }
    }
}
