using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.Department
{
    public class DepartmentDTO
    {
        public string DepartmentName { get; set; }
        public string Alias { get; set; }
    }
    public class DepartmentResponse: DepartmentDTO
    {
        [Required]
        public int Id { get; set; }
    }
}
