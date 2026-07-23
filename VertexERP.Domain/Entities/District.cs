using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Entities
{
    public class District : EntityBase
    {
        [ForeignKey("Province")]
        [Required]
        public int ProvienceId { get; set; }

        public virtual required Province Province { get; set; }

        [MaxLength(10)]
        public required string DistrictCode { get; set; }

        [MaxLength(100)]
        public required string DistrictName { get; set; }
    }
}
