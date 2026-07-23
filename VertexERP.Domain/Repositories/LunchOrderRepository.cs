using VertexERP.Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;
using VertexERP.Service.LunchOrders;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VertexERP.Domain.Repositories
{
    public class LunchOrderRepository : RepositoryBase<LunchOrder>, ILunchOrderRepository
    {
        private readonly VertexERPDbContext _context;
        public LunchOrderRepository(VertexERPDbContext repositoryContext, VertexERPDbContext context) : base(repositoryContext)
        {
            _context = context;
        }

        public async Task<LunchOrderDetailResponseDto> GetEmployeesDinnerDetails(
         DateOnly fromDate,
         DateOnly toDate,
         string filterQuery = null,
         int pageSize = 10,
         int pageCount = 1,
         LunchOrderType? orderType = null)
        {
            try
            {


                int offset = (pageCount - 1) * pageSize;

                var sqlQuery = @"
                    SELECT 
                        l.[Id] AS Id,
                        u.[Id] AS UserId,
                        u.[FullName] AS EmployeeName,
                        ISNULL(l.[LunchOrderType], 4) AS Preference,
                        l.[Date]
                    FROM
                        [Employees] e
                    LEFT JOIN
                        [AspNetUsers] u ON e.[UserId] = u.[Id]
                    LEFT JOIN
                        [LunchOrders] l ON e.[Id] = l.[EmployeeId]
                    WHERE
                        u.[IsActive] = 1
                        AND (@filterQuery IS NULL OR LOWER(u.[FullName]) LIKE LOWER(@filterQuery))
                        AND (
                            l.[Date] IS NULL
                            OR (
                                (@fromDate IS NULL OR CAST(l.[Date] AS DATE) >= @fromDate)
                                AND (@toDate IS NULL OR CAST(l.[Date] AS DATE) <= @toDate)
                            )
                        )
                        AND (@orderType IS NULL OR l.[LunchOrderType] = @orderType)
                    ORDER BY 
                        u.[FullName] DESC, l.[Id] DESC;
                ";


                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@filterQuery", string.IsNullOrEmpty(filterQuery) ? (object)DBNull.Value : $"%{filterQuery}%"),
                    new SqlParameter("@fromDate", fromDate),
                    new SqlParameter("@toDate", toDate),
                    new SqlParameter("@orderType", orderType.HasValue ? (object)orderType.Value : DBNull.Value),
                };


                var responses = await _context.Database
                    .SqlQueryRaw<DinnerPreferenceFlatResponse>(sqlQuery, parameters.ToArray())
                    .ToListAsync();

                var dateRange = Enumerable.Range(0, (toDate.ToDateTime(TimeOnly.MinValue) - fromDate.ToDateTime(TimeOnly.MinValue)).Days + 1)
                    .Select(offset => fromDate.AddDays(offset))
                    .ToList();

                var groupedResponses = responses
                    .GroupBy(r => new { r.UserId, r.EmployeeName })
                    .Select(g =>
                    {
                        var existingDates = g
                            .Where(x => x.Date != null)
                            .ToDictionary(x => x.Date.Value, x => x);

                        var filledData = dateRange
                          .Select(d =>
                          {
                              if (existingDates.TryGetValue(d, out var existingResponse))
                              {
                                  string preferenceString = existingResponse.Preference switch
                                  {
                                      1 => "Veg",
                                      2 => "NonVeg",
                                      3 => "NA",
                                      _ => "Not Filled" 
                                  };

                                  return new DinnerPreferenceData
                                  {
                                      Id = existingResponse.Id,
                                      Date = existingResponse.Date,
                                      Day =  existingResponse.Date.Value.ToString("dddd, MMM dd"),
                                      Preference = preferenceString 
                                  };
                              }
                              else
                              {
                                  return new DinnerPreferenceData
                                  {
                                      Id = null,
                                      Date = d,
                                      Day = d.ToString("dddd, MMM dd"),
                                      Preference = "Not Filled"
                                  };
                              }
                          })
                          .ToList();

                        return new DinnerPreferenceResponse
                        {
                            UserId = g.Key.UserId,
                            EmployeeName = g.Key.EmployeeName,
                            Data = filledData
                        };
                    })
                    .Skip((pageCount - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();



                var countQuery = @"
                    SELECT COUNT(DISTINCT u.[Id]) AS TotalCount
                    FROM
                        [Employees] e
                    LEFT JOIN
                        [AspNetUsers] u ON e.[UserId] = u.[Id]
                    LEFT JOIN
                        [LunchOrders] l ON e.[Id] = l.[EmployeeId]
                    WHERE
                        u.[IsActive] = 1
                        AND (@filterQuery IS NULL OR LOWER(u.[FullName]) LIKE LOWER(@filterQuery))
                        AND (@orderType IS NULL OR l.[LunchOrderType] = @orderType)
                        AND (
                            l.[Date] IS NULL OR
                            (@fromDate IS NULL OR CAST(l.[Date] AS DATE) >= @fromDate)
                        )
                        AND (
                            l.[Date] IS NULL OR
                            (@toDate IS NULL OR CAST(l.[Date] AS DATE) <= @toDate)
                        )
                ";

                var countParameters = new List<SqlParameter>
                    {
                        new SqlParameter("@filterQuery", string.IsNullOrEmpty(filterQuery) ? DBNull.Value : $"%{filterQuery}%"),
                        new SqlParameter("@fromDate", fromDate),
                        new SqlParameter("@toDate", toDate),
                        new SqlParameter("@orderType", orderType.HasValue ? (object)orderType.Value : DBNull.Value)
                    };


                var totalCount = await _context.Database
                    .SqlQueryRaw<CountResult>(countQuery, countParameters.ToArray())
                    .FirstOrDefaultAsync();

                return new LunchOrderDetailResponseDto()
                {
                    Employees = groupedResponses,
                    TotalCount = totalCount.TotalCount
                };
            }
            catch(Exception e)
            {
                throw e;
            }
        }
    }
}
