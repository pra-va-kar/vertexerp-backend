using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class AssetReturn : EntityBase
    {
        public AssetReturnStatus Status { get; set; } = AssetReturnStatus.Pending;
        public decimal Quantity { get; set; }
        [ForeignKey("AssetRequest")]
        public int AssetRequestId { get;set; }
        public AssetRequest AssetRequest { get; set; }
        public string? Remarks { get; set; }
        [ForeignKey("Approver")]
        public string? ApprovedBy { get; set; }
        public ApplicationUser Approver { get; set; }

    }
}
