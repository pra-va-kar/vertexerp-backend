using System.ComponentModel.DataAnnotations;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class AssetRequestLog : EntityBase
    {
        public required int AssetRequestId { get; set; }

        [StringLength(200)]
        public string Requester { get; set; }

        [StringLength(200)]
        public string Approver { get; set; }

        [StringLength(500)]
        public string Remarks { get; set; }
        public AssetRequestStatus Status { get; set; }
    }
}
