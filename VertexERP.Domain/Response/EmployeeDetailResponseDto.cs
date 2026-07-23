using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Response
{
    public class EmployeeDetailResponseDto
    {
        public List<EmployeeResponse> Employees { get; set; }
        public int TotalCount { get; set; }
    }
}
