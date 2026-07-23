using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Common.Response
{
    public class ReferenceMaterialDto
    {
        public int DepartmentId { get; set; }
        public string Link { get; set; }
    }

    public class ReferenceMaterialResponseDto : ReferenceMaterialDto
    {
        public string? DepartmentName { get; set; }
    }
    public class ReferenceMaterialDetailedResponseDto
    {
        public List<ReferenceMaterialResponseDto> Materials { get; set; }
        public int TotalCount { get; set; }
    }
    public class ReferenceMaterialTrackingResponseDto
    {
        public int CompletionStatus { get; set; }
        public string? CompletionStatusName { get; set; }
        public string? FullName { get; set; }
        public string? DepartmentName { get; set; }
        public int? DepartmentId { get; set; }
        public DateTimeOffset CreatedOn { get; set; }
        public string? UserId { get; set; }
        public int? EmployeeId { get; set; }

    }
    public class ReferenceMaterialTrackingDetailedResponseDto
    {
        public List<ReferenceMaterialTrackingResponseDto> TrackingMaterials { get; set; }
        public int TotalCount { get; set; }
    }
}
