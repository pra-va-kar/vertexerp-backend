using System.ComponentModel.DataAnnotations.Schema;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class ResignationDetail : EntityBase
    {
        [ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }
        public required string Reason { get; set; }
        public required DateOnly LastDate { get; set; }
        public ResignationStatus Status { get; set; }
        public string? ApproverRemarks { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
