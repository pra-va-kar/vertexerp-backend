using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.Dashboard
{
    public class LeaveRequestDashboardDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string LeaveType { get; set; }
        public decimal LeaveCount { get; set; }
        public HalfDayType? HalfDayShift { get; set; }
        public string? HalfDayShiftName { get; set; }
    }
}
