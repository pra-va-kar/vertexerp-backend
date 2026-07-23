using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class EmployeeAddress : EntityBase
    {
        [ForeignKey("Employee")]
        public int? EmployeeId { get; set; } 
        [ForeignKey("District")]
        public int? DistrictId { get; set; }
        [ForeignKey("Province")]
        public int? ProvinceId { get; set; }
        [ForeignKey("LocalLevel")]
        public int? LocalLevelId { get; set; }
        public string? Street { get; set; }
        public string? HouseNumber { get; set; }
        public AddressType AddressType { get; set; }
        public virtual LocalLevel LocalLevel { get; set; }
        public virtual Province Province { get; set; }
        public virtual District District { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
