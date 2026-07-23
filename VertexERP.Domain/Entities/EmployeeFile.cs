using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class EmployeeFiles : EntityBase
    {
        public string FilePath { get; set; }
        public EmployeeFileType FileType { get; set; }
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
