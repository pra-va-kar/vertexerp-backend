using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.Experience
{
    public class ExperienceDTO
    {
        public int? Id {  get; set; }
        [MaxLength(300)]
        public string Name {  get; set; }
    }
}
