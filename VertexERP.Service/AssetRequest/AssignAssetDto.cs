using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.AssetRequest
{
    public class AssignAssetDto
    {
        public int EmployeeId { get; set; }
        public int Quantity { get; set; }
        public int AssetId { get; set; }    
        public string? Remarks { get;set; }
    }
}
