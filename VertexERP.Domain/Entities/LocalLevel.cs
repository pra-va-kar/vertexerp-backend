using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Entities
{
    public class LocalLevel : EntityBase
    {
        [Required]
        public int DistrictId { get; set; }

        [MaxLength(200)]
        public required string LocalLevelName { get; set; }

        [MaxLength(10)]
        public required string LocalLevelCode { get; set; }

        [Required]
        public int NumberOfWards { get; set; }

        [Required]
        public LocalLevelType LocalLevelType { get; set; }
    }
}
