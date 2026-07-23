using System.ComponentModel.DataAnnotations;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class Project : EntityBase
    {
        [Required]
        [MaxLength(200)]
        public string ProjectName { get; set; } = string.Empty;
        [MaxLength(500)]
        public string? ProjectDescription { get; set; }
        public ProjectStatus ProjectStatus { get; set; }
        [Required]
        public DateTimeOffset StartDate { get; set; } = DateTimeOffset.Now;
        [Required]
        public DateTimeOffset EndDate { get; set; } = DateTimeOffset.Now.AddDays(1);
        public string? Remarks { get; set; }
        public ICollection<Utilization> Employees { get; set; } = new List<Utilization>();
    }
}
