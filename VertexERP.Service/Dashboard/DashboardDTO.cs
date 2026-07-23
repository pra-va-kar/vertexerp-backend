namespace VertexERP.Service.Dashboard
{
    public class DepartmentWiseEmployee
    {
        public string Department { get; set; }
        public int NumberOfEmployee { get; set; }
    }

    public class DesignationWiseEmployee
    {
        public string Designation { get; set; }
        public int NumberOfEmployee { get; set; }
    }

    public class GenderWiseEmployee
    {
        public string Gender { get; set; }
        public int NumberOfEmployee { get; set; }
    }
    public class DinnerDTO
    {
        public string DinnerOrderType { get; set; }
        public int Count { get; set; }
    }

    public class LeaveDTO
    {
        public int LeaveCount { get; set; }
    }
    public class EmployeeTypeDTO
    {
        public string EmployeeType { get; set; }
        public int Count { get; set; }
    }
    public class DateDTO
    {
        public DateOnly AD { get; set; }
        public string BS { get; set; }
        public string Day { get; set; }
        public string Time { get; set; }
    }
    public class AttendanceDTO
    {
        public int PresentEmployeeCount { get; set; }
        public int RemainingEmployees { get; set; }
    }
    public class PunchInPunchOutDTO
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public DateTimeOffset? PunchInTime { get; set; }
        public DateTimeOffset? PunchOutTime { get; set; }
    }
    public class PunchInPunchOutTimeDTO
    {
        public DateTimeOffset? PunchInTime { get; set; }
        public DateTimeOffset? PunchOutTime { get; set; }
    }
}
