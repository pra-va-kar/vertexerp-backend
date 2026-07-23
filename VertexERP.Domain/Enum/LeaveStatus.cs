namespace VertexERP.Domain.Enum
{
    public enum LeaveStatus
    {
        Pending = 1,
        Forwarded = 2,
        Approved = 3,
        Rejected = 4,
        Cancelled = 5,
        Edited = 6,
    }
    public static class LeaveStatusStrings
    {
        public const string Pending = "Leave Requested";
        public const string Forwarded = "Leave Forwarded";
        public const string Approved = "Leave Approved";
        public const string Rejected = "Leave Rejected";
        public const string Cancelled = "Leave Cancelled";
        public const string Edited = "Leave Edited";

        public static string GetLeaveStatusString(LeaveStatus status)
        {
            return status switch
            {
                LeaveStatus.Pending => Pending,
                LeaveStatus.Forwarded => Forwarded,
                LeaveStatus.Approved => Approved,
                LeaveStatus.Rejected => Rejected,
                LeaveStatus.Cancelled => Cancelled,
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
            };
        }
    }

    public enum HalfDayType
    {
        FirstHalf = 1,
        SecondHalf = 2,
    }
}
