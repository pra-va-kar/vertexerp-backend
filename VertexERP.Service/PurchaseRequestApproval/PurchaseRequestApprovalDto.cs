using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.PurchaseRequestApproval
{
    public class PurchaseRequestApprovalDto
    {
        public string ApproverId { get; set; }
    }
    public class ForwardPurchaseRequestApprovalDto : PurchaseRequestApproverStatusDto
    {
        public string NewApprover { get; set; }
    }
    public class PurchaseRequestApproverStatusDto
    {
        public int PurchaseRequestApprovalId { get; set; }
        public string? Remarks { get; set; }
    }
    public class PurchaseRequestApproverDto
    {
        public int Id { get; set; }
        public int PurchaseRequestId { get; set; }
        public string PurchaseRequestName { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public List<ApproverStatusDto> Approvers { get; set; }
    }
    public class VendorApproversDto
    {
        public int PurchaseRequestId { get; set; }
        public List<string> Approvers { get; set; }
    }
    public class ApproverStatusDto
    {
        public string ApproverId { get; set; }
        public string ApproverName { get; set; }
        public string Status { get; set; }
        public string? Remarks { get; set; }
    }
}
