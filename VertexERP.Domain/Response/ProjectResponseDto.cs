using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Response
{
    public class ProjectResponseDto
    {
        public string Project { get; set; }
        public string Description { get; set; }
        public ProjectStatus Status { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public string? Remarks { get; set; }
        public DateTimeOffset AssignedOn { get; set; }
        public double PercentageAllocated { get; set; }
    }
}
