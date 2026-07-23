using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.Designation
{
    public class DesignationDTO
    {
        public string Designation { get; set; }
    }
    public class DesignationResponse : DesignationDTO
    {
        [Required]
        public int Id { get; set; }
    }
}