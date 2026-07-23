using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.AwsService;

namespace VertexERP.Service.OrganizationChart
{
    public class OrganizationChartService : IOrganizationChartService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IAwsService _awsService;

        public OrganizationChartService(IEmployeeRepository employeeRepository, IAwsService awsService)
        {
            _employeeRepository = employeeRepository;
            _awsService = awsService;
        }
        public async Task<List<OrganizationChartDto>> Get()
        {
            var orgChart = await _employeeRepository.GetOrganizationChartAsync();
            var employeeDictionary = new Dictionary<int, OrganizationChartDto>();

            foreach (var emp in orgChart)
            {
                employeeDictionary[emp.EmployeeId] = new OrganizationChartDto
                {
                    Id = emp.EmployeeId,
                    Photo = String.IsNullOrEmpty(emp.Photo) ? null : await _awsService.GetDocumentUrl(emp.Photo),
                    FullName = emp.FullName,
                    Email = emp.Email,
                    Designation = emp.Designation,
                    Department = emp.Department,
                    SubOrdinates = new List<OrganizationChartDto>()
                };
            }

            foreach (var emp in orgChart)
            {
                if (emp.SupervisorId != null && employeeDictionary.ContainsKey(emp.SupervisorId.Value))
                {
                    employeeDictionary[emp.SupervisorId.Value].SubOrdinates.Add(employeeDictionary[emp.EmployeeId]);
                }
            }

            var rootEmployees = employeeDictionary.Values
                .Where(emp => orgChart.Any(e => e.EmployeeId == emp.Id && e.SupervisorId == null))
                .ToList();

            return rootEmployees;
        }
    }
}
