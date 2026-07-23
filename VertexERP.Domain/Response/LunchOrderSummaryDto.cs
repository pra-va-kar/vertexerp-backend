using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.LunchOrders
{
    public class LunchOrderSummaryDto
    {
        public int VegCount { get; set; }
        public int NonVegCount { get; set; }
        public int NACount { get; set; }
        public int NotFilledCount { get; set; }
    }

}
