namespace VertexERP.Service.VendorProposalApprover
{
    public class VendorProposalApproverDto
    {
            public int Id { get; set; }
            public int PurchaseRequestId { get; set; }
            public string CreatedBy { get; set; }
            public string CreatedOn { get; set; }
            public string Status { get; set; }
            public string PurchaseRequestName { get; set; }
            public List<string> Approvers { get; set; }
    }
    public class VendorProposalStatusDto
    {
        public int VendorRequestApprovalId { get; set; }
        public string? Remarks { get; set; }
    }
}
