using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class InterviewEvaluation : EntityBase
    {
        [StringLength(500)]
        public string? Pros { get; set; }
        [StringLength(500)]
        public string? Cons { get; set; }
        [StringLength(500)]
        public string? Remarks { get; set; }
        [ForeignKey(nameof(Vacancy))]
        public int VacancyId { get; set; }
        [ForeignKey(nameof(Employee))]
        public int InterviewerId { get; set; }
        [ForeignKey(nameof(Interviewee))]
        public int IntervieweeId { get; set; }
        public InterviewStatus Status { get; set; }
        public virtual Employee Employee { get; set; }
        public virtual VacancyReferall Interviewee { get; set; }
        public virtual Vacancy Vacancy { get; set; }
    }
}
