namespace VertexERP.Domain.Response
{
    public class EmployeeResponse
    {

        public string EmpCode { get; set; }
        public int EmpId { get;set; }
        public string EmpName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string? TeamLead { get; set; }
        public string? WorkShift { get; set; }
        public string? BranchName { get; set; }
        public int? EmployeeType { get;set; }
        public string? EmploymentType { get; set; }
    }

}
