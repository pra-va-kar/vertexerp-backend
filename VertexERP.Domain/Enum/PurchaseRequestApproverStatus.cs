
namespace VertexERP.Domain.Enum
{
    public enum PurchaseRequestApproverStatus
    {
        [DisplayString("Sent for Approval")]
        SendForApproval = 1,

        [DisplayString("Approved")]
        Approved = 2,

        [DisplayString("Rejected")]
        Declined = 3,

        [DisplayString("Approved and Forwarded")]
        ApprovedAndForwarded = 4,
    }
    public enum VendorProposalApproverStatus
    {
        [DisplayString("BID Sent for Approval")]
        BIDSendForApproval = 1,
        [DisplayString("Approved")]
        Approved = 2,
        [DisplayString("Rejected")]
        Declined = 3,
    }
}
