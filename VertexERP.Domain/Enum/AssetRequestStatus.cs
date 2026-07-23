namespace VertexERP.Domain.Enum
{
    public enum AssetRequestStatus
    {
        Pending = 0,
        Forwarded = 1,
        Approved = 2,
        Declined = 3,
        Returned = 4,
        Cancelled = 5,
        Assigned = 6
    }
    public enum AssetReturnStatus
    {
        Pending = 0,
        Returned = 1,
        Cancelled = 2,
        Rejected = 3
    }
}
