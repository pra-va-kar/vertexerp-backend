using VertexERP.Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Domain.Entities
{
    public class PurchaseRequest : EntityBase
    {
        public string Name {  get; set; }
        public string? Attachment {  get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateOnly Deadline { get; set; }
        public PurchaseRequestStatus Status { get; set; }
    }
}
