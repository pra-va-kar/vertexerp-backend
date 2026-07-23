namespace VertexERP.Domain.Response
{
    public class UtilizationResponseDto
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public double Percentage { get; set; }
        public DateTimeOffset AssignedOn { get; set; }
    }
}
