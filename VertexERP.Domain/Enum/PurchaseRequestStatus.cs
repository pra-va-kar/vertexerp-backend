using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Enum
{
    public enum PurchaseRequestStatus
    {
        [DisplayString("Saved to Draft")]
        SavedToDraft = 1,
        [DisplayString("Email Sent to Vendor")]
        EmailSendToVender = 2,
        [DisplayString("Purchase Request Cancelled")]
        CancelPurchaseRequest = 3,
        [DisplayString("RFQ send for Approval")]
        SendForApproval = 4,
        [DisplayString("RFQ Approved")]
        PurchaseRequestApproved = 5,
        [DisplayString("BID Approved")]
        BIDApproved = 6,
        [DisplayString("GRN Sent")]
        GRNSent = 7,
        [DisplayString("RFQ Sent to Vender")]
        RFQSentToVender = 8,
        [DisplayString("BID send for Approval")]
        BIDSendForApproval = 9,
        [DisplayString("RFQ Declined")]
        PurchaseRequestDeclined = 10,
        [DisplayString("BID Rejected")]
        BIDRejected = 11,
    }
}
