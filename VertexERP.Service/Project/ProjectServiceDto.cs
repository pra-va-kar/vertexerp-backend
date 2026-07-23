using System.ComponentModel.DataAnnotations;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.Project
{
    public class ProjectServiceDto
    {
        public int? Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public ProjectStatus Status { get; set; } = ProjectStatus.Ongoing;
        public string? Remarks {  get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
    }
}
