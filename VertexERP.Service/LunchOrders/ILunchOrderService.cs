using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;
using VertexERP.Service.LunchOrders;

namespace VertexERP.Service.LunchOrdersService
{
    public interface ILunchOrderService
    {
        void ValidateLunchOrderRequest(LunchOrderRequestDto request, List<string> errors);

        Task SaveLunchOrder(LunchOrderRequestDto request, List<string> errors);
        Task<LunchOrderDetailResponseDto> GetEmployeesDinnerDetails(
              DateOnly fromDate,
              DateOnly toDate,
              string filterQuery = null,
              int pageSize = 10,
              int pageCount = 1,
               LunchOrderType? orderType = null);
              
              
        Task<List<LunchOrderDto>> GetDinnerSheetForWeekAsync(string userId);
        Task<LunchOrderSummaryDto> GetLunchOrderSummaryAsync(DateOnly? date);
        Task<string> SaveLunchForSingleDay(SingleDayLunchOrderDTO request, List<string> errors);

        void ValidateSingleDayLunchOrderRequest(SingleDayLunchOrderDTO request, List<string> errors);
    }
}
