namespace VertexERP.Service.OrganizationChart
{
    public class OrganizationChartDto
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string? Photo { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public List<OrganizationChartDto> SubOrdinates { get; set; } = new List<OrganizationChartDto>();
    }
}
