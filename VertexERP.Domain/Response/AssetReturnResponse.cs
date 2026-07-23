using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Response
{
    public class AssetReturnResponse
    {
        public int? Id { get; set; }
        public int AssetRequestId { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? RequestedQuantity{ get; set; }
        public string? AssetName { get; set; }
        public string? AssetType { get; set; }
        public string? RequestedBy { get; set; }
        public string? UnitType { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public string? Remarks { get; set; }
    }
}
