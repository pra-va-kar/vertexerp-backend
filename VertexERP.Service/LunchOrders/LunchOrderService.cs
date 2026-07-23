using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.LunchOrders;

namespace VertexERP.Service.LunchOrdersService
{
    public class LunchOrderService : ILunchOrderService
    {
        private readonly ILunchOrderRepository _lunchOrderRepository;
        private readonly IMapper _mapper;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IEmployeeLeaveRepository _employeeLeaveRepository;
        TimeZoneInfo nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");

        public LunchOrderService(ILunchOrderRepository lunchOrderRepository, IMapper mapper, IEmployeeRepository employeeRepository, IEmployeeLeaveRepository employeeLeaveRepository)
        {
            _lunchOrderRepository = lunchOrderRepository;
            _mapper = mapper;
            _employeeRepository = employeeRepository;
            _employeeLeaveRepository = employeeLeaveRepository;
        }
        public async Task SaveLunchOrder(LunchOrderRequestDto request, List<string> errors)
        {
            var employee = await (await _employeeRepository.FindByCondition(x => x.UserId == request.UserId)).FirstOrDefaultAsync();
            if (employee == null)
            {
                errors.Add($"Employee not found for UserId: {request.UserId}");
                return;
            }

            var currentWeek = GetWeekOfYear(DateOnly.FromDateTime(DateTime.Now));
            var currentYear = DateTime.Now.Year;
            var existingLunchOrders = (await _lunchOrderRepository
                .FindByCondition(x => x.EmployeeId == employee.Id && x.Date.Year == currentYear))
                .AsEnumerable()
                .Where(x => GetWeekOfYear(x.Date) == currentWeek)
                .ToList();

            var approvedLeaves = (await _employeeLeaveRepository
            .FindByCondition(x => x.EmployeeId == employee.Id && x.Status == LeaveStatus.Approved))
            .Include(e => e.EmployeeLeaveDates)
            .Where(x => x.EmployeeLeaveDates.Any(ld => ld.Date.Year == currentYear))
            .ToList();


            foreach (var order in request.lunchOrders)
            {
                bool isOnLeave = approvedLeaves.Any(leave => leave.EmployeeLeaveDates.Any(ld => ld.Date == order.Date));
                var existingLunchOrder = existingLunchOrders.FirstOrDefault(x => x.Date == order.Date);

                if (existingLunchOrder != null)
                {
                    existingLunchOrder.LunchOrderType = isOnLeave ? LunchOrderType.NA : order.LunchOrderType;
                    await _lunchOrderRepository.Update(existingLunchOrder);
                }
                else
                {
                    var lunchOrder = _mapper.Map<LunchOrder>(order);
                    lunchOrder.EmployeeId = employee.Id;
                    lunchOrder.LunchOrderType = isOnLeave ? LunchOrderType.NA : lunchOrder.LunchOrderType;
                    await _lunchOrderRepository.Create(lunchOrder);
                }
            }
            await _lunchOrderRepository.SaveChanges();
        }

        public void ValidateLunchOrderRequest(LunchOrderRequestDto request, List<string> errors)
        {
            if (IsWeekend(DateOnly.FromDateTime(DateTime.Now)))
            {
                errors.Add("Lunch orders cannot be submitted on Saturdays or Sundays.");
                return;
            }

            if (request.lunchOrders == null || request.lunchOrders.Count != 5)
            {
                errors.Add("Exactly 5 lunch orders are required.");
                return;
            }

            var currentWeek = GetWeekOfYear(DateOnly.FromDateTime(DateTime.Now));
            var currentYear = DateTime.Now.Year;
            var dateSet = new HashSet<DateOnly>();

            foreach (var order in request.lunchOrders)
            {
                if (IsWeekend(order.Date))
                {
                    errors.Add($"The date {order.Date} falls on a weekend. Lunch orders cannot be placed on weekends.");
                    return;
                }

                var orderWeek = GetWeekOfYear(order.Date);
                var orderYear = order.Date.Year;

                if (orderWeek != currentWeek || orderYear != currentYear)
                {
                    errors.Add($"The date {order.Date} is not within the current week.");
                    return;
                }

                if (!dateSet.Add(order.Date))
                {
                    errors.Add($"The date {order.Date} is provided more than once in the lunch orders.");
                    return;
                }
            }
        }

        public async Task<string> SaveLunchForSingleDay(SingleDayLunchOrderDTO request, List<string> errors)
        {
            var employee = await (await _employeeRepository.FindByCondition(x => x.UserId == request.UserId)).FirstOrDefaultAsync();
            if (employee == null)
            {
                errors.Add($"Employee not found for UserId: {request.UserId}");
                return (string.Join(",", errors));
            }
            DateTime current = DateTime.UtcNow;
            DateTime nepalTime = TimeZoneInfo.ConvertTimeFromUtc(current, nepalTimeZone);
            DateTime fivePM = nepalTime.Date.AddHours(17);
            if (nepalTime >= fivePM)
            {
                errors.Add("Cannot fill the dinner sheet after 5 P.M.");
                return (string.Join(",", errors));
            }
            var currentYear = DateTime.Now.Year;
            DateOnly currentDate = DateOnly.FromDateTime(DateTime.Now);
            DateOnly mondayOfWeek = currentDate.AddDays(-(int)currentDate.DayOfWeek + (int)DayOfWeek.Monday);
            DateOnly fridayOfWeek = mondayOfWeek.AddDays(4);
            var existingLunchOrders = (await _lunchOrderRepository
             .FindByCondition(x => x.EmployeeId == employee.Id && x.Date >= mondayOfWeek && x.Date <= fridayOfWeek))
             .ToList();

            var approvedLeaves = (await _employeeLeaveRepository
            .FindByCondition(x => x.EmployeeId == employee.Id && x.Status == LeaveStatus.Approved))
            .Include(e => e.EmployeeLeaveDates)
            .Where(x => x.EmployeeLeaveDates.Any(ld =>
                ld.Date.Year == currentYear &&
                ld.Date >= mondayOfWeek && ld.Date <= fridayOfWeek))
            .ToList();

            var ordersToSave = new List<LunchOrder>();
            for (DateOnly day = mondayOfWeek; day <= fridayOfWeek; day = day.AddDays(1))
            {
                bool isOnLeave = approvedLeaves.Any(leave => leave.EmployeeLeaveDates.Any(ld => ld.Date == day));
                if (isOnLeave)
                {
                    continue;
                }
                var existingOrder = existingLunchOrders.FirstOrDefault(x => x.Date == day);
                if (existingOrder != null)
                {
                    if (existingOrder.LunchOrderType == LunchOrderType.NotFilled)
                    {
                        existingOrder.LunchOrderType = (day == currentDate) ? request.OrderType : LunchOrderType.NotFilled;
                        existingOrder.UpdatedBy = employee.UserId;
                        existingOrder.UpdatedOn = DateTimeOffset.Now;
                    }
                    else
                    {
                        existingOrder.LunchOrderType = existingOrder.LunchOrderType;
                    }
                    await _lunchOrderRepository.Update(existingOrder);
                }
                else
                {
                    var lunchOrder = new LunchOrder
                    {
                        EmployeeId = employee.Id,
                        Date = day,
                        LunchOrderType = (day == currentDate) ? request.OrderType : LunchOrderType.NotFilled,
                        CreatedBy = employee.UserId,
                        CreatedOn = DateTimeOffset.Now
                    };
                    ordersToSave.Add(lunchOrder);
                }
            }

            if (ordersToSave.Any())
            {
                await _lunchOrderRepository.AddRange(ordersToSave);
            }
            await _lunchOrderRepository.SaveChanges();
            return ("Dinner Order added successfully.");
        }

        public void ValidateSingleDayLunchOrderRequest(SingleDayLunchOrderDTO request, List<string> errors)
        {
            var currentDate = DateOnly.FromDateTime(DateTime.Now);
            if (IsWeekend(currentDate))
            {
                errors.Add($"The date {currentDate} falls on a weekend. Lunch orders cannot be placed on weekends.");
                return;
            }

            var currentWeek = GetWeekOfYear(currentDate);
            var currentYear = currentDate.Year;

            if (currentWeek != GetWeekOfYear(DateOnly.FromDateTime(DateTime.Now)) || currentYear != DateTime.Now.Year)
            {
                errors.Add($"The date {currentDate} is not within the current week.");
                return;
            }
        }
        public async Task<List<LunchOrderDto>> GetDinnerSheetForWeekAsync(string userId)
        {
            var employee = await (await _employeeRepository.FindByCondition(x => x.UserId == userId)).FirstOrDefaultAsync();
            if (employee == null)
            {
                return new List<LunchOrderDto>();
            }
            var currentWeek = GetWeekOfYear(DateOnly.FromDateTime(DateTime.Now));
            var currentYear = DateTime.Now.Year;
            var dinnerOrders = (await _lunchOrderRepository
                .FindByCondition(x => x.EmployeeId == employee.Id && x.Date.Year == currentYear))
                .AsEnumerable()
                .Where(x => GetWeekOfYear(x.Date) == currentWeek)
                .OrderBy(x => x.Date)
                .ToList();
            if (dinnerOrders.Any())
            {
                var dinnerOrderResponses = _mapper.Map<List<LunchOrderDto>>(dinnerOrders);
                return dinnerOrderResponses;
            }
            var today = DateOnly.FromDateTime(DateTime.Now);
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
            var endOfWeek = startOfWeek.AddDays(4);
            var response = new List<LunchOrderDto>();
            for (var date = startOfWeek; date <= endOfWeek; date = date.AddDays(1))
            {
                response.Add(new LunchOrderDto
                {
                    Date = date,
                    LunchOrderType = LunchOrderType.NotFilled,
                });
            }
            var orderedResponse = response.OrderBy(r => r.Date).ToList();
            return orderedResponse;
        }


        public async Task<LunchOrderSummaryDto> GetLunchOrderSummaryAsync(DateOnly? date)
        {
            var employees = await _employeeRepository.FindAll();
            var lunchOrders = await (await _lunchOrderRepository
                .FindByCondition(x => x.Date == date))
                .ToListAsync();

            var summary = lunchOrders
                .GroupBy(order => order.LunchOrderType)
                .Aggregate(new LunchOrderSummaryDto(), (acc, group) =>
                {
                    switch (group.Key)
                    {
                        case LunchOrderType.Veg:
                            acc.VegCount = group.Count();
                            break;
                        case LunchOrderType.NonVeg:
                            acc.NonVegCount = group.Count();
                            break;
                        case LunchOrderType.NA:
                            acc.NACount = group.Count();
                            break;
                    }
                    return acc;
                });

            var filledEmployees = lunchOrders.Select(order => order.EmployeeId).Distinct();
            summary.NotFilledCount = employees.Count() - filledEmployees.Count();

            return summary;
        }




        private int GetWeekOfYear(DateOnly date)
        {
            var cultureInfo = System.Globalization.CultureInfo.CurrentCulture;
            return cultureInfo.Calendar.GetWeekOfYear(
                date.ToDateTime(TimeOnly.MinValue),
                System.Globalization.CalendarWeekRule.FirstDay,
                DayOfWeek.Monday
            );
        }
        private bool IsWeekend(DateOnly date)
        {
            DayOfWeek day = date.DayOfWeek;
            return day == DayOfWeek.Saturday || day == DayOfWeek.Sunday;
        }
        public async Task<LunchOrderDetailResponseDto> GetEmployeesDinnerDetails(
            DateOnly fromDate,
            DateOnly toDate,
            string filterQuery = null,
            int pageSize = 10,
            int pageCount = 1,
            LunchOrderType? orderType = null
            )
        {
            return await _lunchOrderRepository.GetEmployeesDinnerDetails(fromDate, toDate, filterQuery, pageSize, pageCount, orderType);
        }
    }
}
