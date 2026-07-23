using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.Utilization
{
    public class EmployeeAllocationDto
    {
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        [Range(1, 100, ErrorMessage = "Percentage must be greater than zero.")]
        public double PercentageAllocated { get; set; }
    }
}
