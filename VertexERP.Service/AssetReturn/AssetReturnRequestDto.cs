using MimeKit.Tnef;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.AssetReturn
{
    public class AssetReturnRequestDto
    {
        public int AssetRequestId { get; set; }
        public decimal Quantity { get; set; }
        [Required]
        public string Remarks { get; set; }
        
    }
    public class AssetReturnDetailResponseDto
    {
        public int Id { get; set; }
        public string? AssetName { get; set; }
        public string? AssetDescription { get; set; }
        public string? AssetType { get; set; }
        public string? AssetUnitType { get; set; }

        public int AssetRequestId { get; set; }
        public decimal Quantity { get; set; }
        public AssetReturnStatus Status { get; set; } = AssetReturnStatus.Pending;
        public string? Remarks { get; set; }
        public string? ApprovedBy { get; set; }
    }
    public class AssetReturnApproveDto
    {
        public AssetReturnStatus UpdateStatus{ get; set; }
        public int AssetReturnId { get; set; }
    }
}
