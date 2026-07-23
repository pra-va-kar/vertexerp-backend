
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.Workshift
{
    public class WorkshiftDto
    {
        public string Name { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
    public class UpdateWorkshiftDto 
    {
        public string? Name { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
    }
    public class DetailWorkshiftDto : WorkshiftDto
    {
        public int Id { get; set; } 
    }
}
