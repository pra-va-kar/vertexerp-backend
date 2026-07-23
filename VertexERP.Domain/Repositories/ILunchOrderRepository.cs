using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface ILunchOrderRepository : IRepositoryBase<LunchOrder>
    {
        Task<LunchOrderDetailResponseDto> GetEmployeesDinnerDetails(
         DateOnly fromDate,
         DateOnly toDate,
         string filterQuery = null,
         int pageSize = 10,
         int pageCount = 1, LunchOrderType? orderType = null);
    }
}
