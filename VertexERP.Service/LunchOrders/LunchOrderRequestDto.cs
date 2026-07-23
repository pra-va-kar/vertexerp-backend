using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.LunchOrdersService
{
    public class LunchOrderRequestDto
    {
        [JsonIgnore]
        public string? UserId { get; set; } 
        public List<LunchOrderDto> lunchOrders { get; set; }
    }

    public class SingleDayLunchOrderDTO
    {
        [JsonIgnore]
        public string? UserId { get; set; }
        public LunchOrderType OrderType { get; set; }
    }
}
