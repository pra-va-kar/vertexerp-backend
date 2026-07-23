using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.Vehicle
{
    public class VehicleDTO
    {
        public int? Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        [StringLength(500)]
        public string Route {  get; set; }
    }
}
