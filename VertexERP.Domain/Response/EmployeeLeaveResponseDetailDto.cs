using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Response
{
    public class EmployeeLeaveResponseDetailDto
    {
        //List<EmployeeLeaveResponseModel> EmployeeLeaves, int TotalCount, Dictionary<LeaveStatus, int> LeaveStatusCounts
        public List<EmployeeLeaveResponseModel>? EmployeeDetailResponse { get; set; }
        public int TotalCount { get; set; } 
        public Dictionary<LeaveStatus,int> LeaveStatusCounts { get; set;}
    }
}
