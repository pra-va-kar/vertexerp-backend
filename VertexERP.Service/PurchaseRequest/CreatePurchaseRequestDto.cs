using VertexERP.Common.Extension;
using VertexERP.Service.PurchaseRequestApproval;
using VertexERP.Service.PurchaseRequestItem;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.PurchaseRequest
{
    public class CreatePurchaseRequestDto
    {
        public int? Id { get; set; }
        public required string PurchaseRequestName { get; set; }
        public required string Deadline { get; set; }
        public List<IFormFile>? Attachment { get; set; }
        public IFormFile ExportedAttachment { get; set; }
        public IList<UserInputAddPurhcaseRequestItemDTO> Items { get; set; }
        public IList<PurchaseRequestApprovalDto> Approvers { get; set; }
        public IList<int> Venders { get; set; } = new List<int>();
    }

    public class VenderData
    {
        public int Id { get; set; }
        public string VenderName { get; set; }
        public string VenderEmail { get; set; }
    }
    public class ApproverData
    {
        public string Id { get; set; }
        public string? ApproverName { get; set; }
        public string? ApproverEmail { get; set; }
        public string? Designation { get; set; }
        public string? Status { get; set; }
        public string? Role { get; set; }
        public string? Remarks { get; set; }
    }
}
