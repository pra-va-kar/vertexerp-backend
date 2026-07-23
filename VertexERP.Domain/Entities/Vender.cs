using System.ComponentModel.DataAnnotations;

namespace VertexERP.Domain.Entities
{
    public class Vender : EntityBase
    {
        [Required]
        [StringLength(500)]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        public string Email { get; set; }


        [StringLength(200)]
        public string? ContactPerson { get; set; }


        [StringLength(20)]
        public string? ContactPersonNumber { get; set; }


        [StringLength(500)]
        public string? ContactPersonEmail { get; set; }


        [StringLength(500)]
        public string? Address { get; set; }

        public bool IsDeleted { get; set; } = false;
        public int? CountryCode { get; set; }
        public string? AlternateContactNumber { get; set; }
    }
}
