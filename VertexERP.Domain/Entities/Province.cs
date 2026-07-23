using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Entities
{
    public class Province : EntityBase
    {
        [MaxLength(10)]
        public required string Code { get; set; }

        [MaxLength(100)]
        public required string Name { get; set; }
    }
}
