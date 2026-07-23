using System.ComponentModel.DataAnnotations;

namespace VertexERP.Domain.Entities
{
    public class RoleMenu
    {
        [Key]
        [Required]  
        public int Id { get; set; }

        [Required]
        public string Role { get; set; }

        [Required]
        public string Menu { get; set; }

        [Required]
        public string Actions { get; set; }
    }
}
