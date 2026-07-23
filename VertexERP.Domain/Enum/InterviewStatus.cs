namespace VertexERP.Domain.Enum
{
    public enum InterviewStatus
    {
        ApprovedForNextRound = 1,
        Denied = 2
    }

    public static class InterviewStatusHelper
    {
        public const string ApprovedForNextRound = "Approved for next round";
        public const string Denied = "Denied";
    }
}
