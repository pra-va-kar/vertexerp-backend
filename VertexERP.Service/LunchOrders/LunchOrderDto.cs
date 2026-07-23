using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.LunchOrdersService
{
    public class LunchOrderDto
    {
        public DateOnly Date { get; set; }
        public LunchOrderType LunchOrderType { get; set; }
    }
}
