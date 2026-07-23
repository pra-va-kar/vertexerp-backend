using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Response
{
    public class LeaveStatusCountResult
    {
        public LeaveStatus Status { get; set; }
        public int Count { get; set; }
    }
}