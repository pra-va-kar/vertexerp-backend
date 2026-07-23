using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Response
{
    public class LunchOrderDetailResponseDto
    {
        //(List<DinnerPreferenceResponse> Employees, int TotalCount)
        public List<DinnerPreferenceResponse> Employees { get; set; }
        public int TotalCount { get; set;}
    }

    public class LunchOrderDropDown
    {
        public LunchOrderType LunchOrderId { get; set; }
        public string LunchOrder {  get; set; }
    }
}
