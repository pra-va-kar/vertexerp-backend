using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace VertexERP.Domain.Response
{
    public class OrganizationChartResponseDto
    {
        public int EmployeeId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string? Photo { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public int? SupervisorId { get; set; }
    }
}
