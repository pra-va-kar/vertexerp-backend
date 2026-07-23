using VertexERP.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.VenderProposal
{
    public class VendorProposalRequest
    {
        public VendorProposalRequest()
        {
            VendorProposalList = new List<VendorProposalDto>();
        }
        public int PurchaseRequestId { get; set; }
        public int SelectedVendorId{ get; set; }
        public string SelectionReason { get; set; }
        public List<VendorProposalDto> VendorProposalList { get; set; }
        public string? SelectedVendorName { get; set; }
    }
    public class VendorProposalDto
    {
        public int PurchaseRequestItemId { get; set; }

        public TaxPayerStatus TaxPayerStatus { get; set; }

        public decimal Price { get; set; }

        public decimal Tax { get; set; }

        public decimal Total { get; set; }

        public int VendorId { get; set; }
        public string? VendorName { get; set; }
        public string? PurchaseRequestName { get; set; }
        public string? DateOfSubmission { get; set; }
    }
    public class VendorProposalRequestEditDto
    {
        public int PurchaseRequestId { get; set; }
        public int SelectedVendorId { get; set; }
        public string SelectionReason { get; set; }
    }

    public class UploadVendorSendAttachmentDto
    {
        public int VendorId { get; set; }
        public int PurchaseRequestId { get; set; }

        [Required]
        public IFormFile Attachment { get; set; }
    }
    public class VendorProposalResponseDto : VendorProposalRequest
    {
        public List<VendorAttachmentDto> VendorSendAttachments { get; set;}
        public List<VendorListDto> VendorList { get; set;}
        public string Status { get; set; }
    }
    public class VendorAttachmentDto
    {
        public int VendorId { get; set; }
        public int PurchaseRequestId { get; set; }
        public string Attachment { get; set; }
    }
    public class AddGoodReceiptNoteDto
    {
        public int PurchaseRequestId { get; set; }
        public int SelectedVendorId { get; set; }
        public IFormFile ExportedAttachment { get; set; }
        public List<OrderedItems> ReceivedItems { get; set; }
    }
    public class OrderedItems
    {
        public int PurchaseRequestItemId { get; set; }
        public int? AssetId { get; set; }
        public string? Remarks { get; set; }
    }
    public class VendorListDto
    {
        public int VendorId { get; set; }
        public string VendorName { get; set; }
    }
}
