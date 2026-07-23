using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class Vacancy : EntityBase
    {
        [MaxLength(300)]
        public string JobTitle { get; set; }
        [ForeignKey("Designation")]
        public int DesignationId { get; set; }
        public virtual Designation Designation { get; set; }
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }
        [MaxLength(300)]
        public string Experience { get; set; }
        public int NumberOfOpenings { get; set; }
        public DateTimeOffset DeadLine { get; set; }
        public string Description { get; set; }
        public string FileUrl { get; set; }
        public bool IsDeleted { get; set; } = false;
        [ForeignKey("Employee")]
        public int? InterviewerId { get; set; }

        public virtual ICollection<VacancyReferall> VacancyReferalls { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
