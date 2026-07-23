using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.EmployeeLeaveRequest
{
    public class EmployeeRequestHistoryDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public decimal LeaveCount { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public string LeaveTypeName { get; set; }
        public string LeaveStatus { get; set; }
        public string LeaveApprovalName { get; set; }
        public string? LeaveReason {  get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? Title { get; set; }
        public HalfDayType? HalfDayShift { get; set; }
        public string? HalfDayShiftName { get; set; }
    }
}
