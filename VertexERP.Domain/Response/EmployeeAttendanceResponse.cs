using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Response
{
    public class EmployeeAttendanceResponse
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public DateTimeOffset? PunchInTime { get; set; }
        public DateTimeOffset? PunchOutTime { get; set; }

        public string Designation { get; set; }
        public string DepartmentType { get; set; }
        public string Status { get; set; }
    }
    public class Time
    {
        public string Day { get; set; }
        public DateTimeOffset? PunchInTime { get; set; }
        public DateTimeOffset? PunchOutTime { get; set; }
        public string? TotalHoursWorked { get; set; }
        public string? Status { get; set; }
        public DateOnly Date { get; set; }
        public bool IsIn10DaysRange
        {
            get
            {
                return Date >= DateOnly.FromDateTime(DateTime.Now.Date).AddDays(-10) ? true : false;
            }
        }
    }
    public class AttendanceResponse
    {
        public string Name { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public List<Time> AttendanceRecords { get; set; }
    }
}
