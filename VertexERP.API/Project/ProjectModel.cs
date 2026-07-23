using System.ComponentModel.DataAnnotations;
using VertexERP.Domain.Enum;

namespace VertexERP.API.Project
{
    public class ProjectModel
    {
        public int? Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(500)]
        public string? Description { get; set; }
        public ProjectStatus? Status { get; set; } = ProjectStatus.Ongoing;
        [Required]
        public DateOnly StartDate { get; set; }
        [Required]
        public DateOnly EndDate { get; set; }
        public string? Remarks { get; set; }
    }

}
