using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VertexERP.Common.Extension;
using VertexERP.Domain;
using VertexERP.Domain.Enum;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VertexERP.Service.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly VertexERPDbContext _context;
        TimeZoneInfo nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");

        public DashboardService(VertexERPDbContext context)
        {
            _context = context;
        }

        public async Task<List<DepartmentWiseEmployee>> GetDepartmentWiseEmployees()
        {
            var sql = @"
             SELECT 
                 d.DepartmentName AS Department, 
                 COALESCE(COUNT(e.Id), 0) AS NumberOfEmployee
             FROM 
                 Department d
             LEFT JOIN 
                 Employees e ON d.Id = e.DepartmentId
             LEFT JOIN
                 AspNetUsers u ON e.UserId = u.Id
             WHERE 
                 d.IsDeleted = 0
                 AND (u.IsActive = 1 OR u.Id IS NULL)
             GROUP BY 
                 d.DepartmentName";


            var dashboardData = await _context.Database
                .SqlQueryRaw<DepartmentWiseEmployee>(sql)
                .ToListAsync();

            return dashboardData;
        }
        public async Task<Dictionary<string, object>> GetEmployeeCount()
        {
            var sql = @"
                        SELECT 
                            g.Type AS Gender, 
                            COUNT(e.Id) AS NumberOfEmployee
                        FROM 
                            Genders g
                        LEFT JOIN 
                            Employees e ON g.Id = e.GenderId
                        LEFT JOIN
                            AspNetUsers u ON e.UserId = u.Id
                        WHERE
                            u.IsActive = 1 OR u.Id IS NULL
                        GROUP BY 
                            g.Type";

            var genderWiseData = await _context.Database
                .SqlQueryRaw<GenderWiseEmployee>(sql)
                .ToListAsync();

            var totalEmployees = genderWiseData.Sum(g => g.NumberOfEmployee);
            var genderDictionary = genderWiseData.ToDictionary(
                g => g.Gender,
                g => g.NumberOfEmployee
            );

            var response = new Dictionary<string, object>
            {
                { "totalEmployee", totalEmployees }
            };

            foreach (var gender in genderWiseData)
            {
                response.Add(gender.Gender, gender.NumberOfEmployee);
            }
            return response;
        }
        public async Task<List<DinnerDTO>> GetDinnerCount()
        {
            var sql = @"
                                    WITH EnumValues AS (
                    SELECT 1 AS LunchOrderType, 'Veg' AS DinnerOrderType
                    UNION ALL
                    SELECT 2 AS LunchOrderType, 'NonVeg' AS DinnerOrderType
                    UNION ALL
                    SELECT 3 AS LunchOrderType, 'NA' AS DinnerOrderType
                    UNION ALL
                    SELECT 4 AS LunchOrderType, 'NotFilled' AS DinnerOrderType
                ),
                EmployeeDinnerData AS (
                    SELECT 
                        e.Id AS EmployeeId,
                        ISNULL(do.LunchOrderType, 4) AS LunchOrderType -- Default to 'NotFilled' (4) if no entry in LunchOrders
                    FROM 
                        Employees e
                    LEFT JOIN 
                        LunchOrders do 
                        ON e.Id = do.EmployeeId 
                        AND do.Date = CAST(GETDATE() AS DATE)
                )
                SELECT 
                    ev.DinnerOrderType,
                    COUNT(edd.EmployeeId) AS Count
                FROM 
                    EnumValues ev
                LEFT JOIN 
                    EmployeeDinnerData edd 
                    ON ev.LunchOrderType = edd.LunchOrderType
                GROUP BY 
                    ev.DinnerOrderType, ev.LunchOrderType
                ORDER BY 
                    ev.LunchOrderType;";


            var result = await _context.Database
                    .SqlQueryRaw<DinnerDTO>(sql)
                    .ToListAsync();
            return result;
        }

        public async Task<LeaveDTO> GetLeaveCount()
        {
            var status = LeaveStatus.Approved;
            var sql = @"
                SELECT 
                    COUNT(el.Id) AS LeaveCount
                FROM
                    EmployeeLeaves el
                INNER JOIN 
                    EmployeeLeaveDates eld ON el.Id = eld.EmployeeLeaveId
                WHERE
                    el.Status = @Status
                    AND CAST(eld.Date AS DATE) = CAST(GETDATE() AS DATE)";

            var result =  _context.Database
                .SqlQueryRaw<LeaveDTO>(sql, new SqlParameter("@Status", status))
                .AsEnumerable()
                .FirstOrDefault();

            return result;
        }


        public async Task<List<EmployeeTypeDTO>> GetEmployeeTypeCount()
        {
            var sql = @"WITH EnumValues AS (
                        SELECT 1 AS EmployeeTypeId, 'PartTime' AS EmployeeType
                        UNION ALL
                        SELECT 2 AS EmployeeTypeId, 'FullTime' AS EmployeeType
                        UNION ALL
                        SELECT 3 AS EmployeeTypeId, 'Contract' AS EmployeeType
                    )
                    SELECT 
                        ev.EmployeeType,
                        COUNT(e.EmployeeType) AS Count
                    FROM 
                        Employees e  
                    INNER JOIN 
                        AspNetUsers u ON e.UserId = u.Id
                        AND isActive = 1
                    RIGHT JOIN
                        EnumValues ev ON ev.EmployeeTypeId = e.EmployeeType 
                    GROUP BY 
                        ev.EmployeeTypeId, ev.EmployeeType
                    ORDER BY 
                        ev.EmployeeTypeId";
            var result = await _context.Database
                    .SqlQueryRaw<EmployeeTypeDTO>(sql)
                    .ToListAsync();
            return result;
        }

        public async Task<DateDTO> GetDateTime()
        {
            DateTime current = DateTime.UtcNow;
            DateTime nepalTime = TimeZoneInfo.ConvertTimeFromUtc(current, nepalTimeZone);
            DateConverter converter = new NepaliDateConverter();
            var currentNepaliDate = converter.ConvertToNepDate(nepalTime);
            var nepaliDateParts = currentNepaliDate.Split('/');
            int nepYear = int.Parse(nepaliDateParts[0]);
            int nepMonth = int.Parse(nepaliDateParts[1]);
            int nepDay = int.Parse(nepaliDateParts[2]);
            string nepMonthName = converter.GetMonthName(nepMonth);
            string formattedNepaliDate = $"{nepDay:D2} {nepMonthName}, {nepYear}";
            DateOnly currentAdDateInNepal = DateOnly.FromDateTime(nepalTime.Date);
            return new DateDTO()
            {
                AD = currentAdDateInNepal,
                BS = formattedNepaliDate,
                Day = nepalTime.DayOfWeek.ToString(),
                Time = nepalTime.ToString("h:mm:ss tt")
            };
        }
        public async Task<AttendanceDTO> GetAttendanceCount()
        {
            var sql = @"
                        SELECT
                            COUNT(a.Id) AS PresentEmployeeCount,
                            (SELECT COUNT(*) 
                             FROM Employees e
                             JOIN AspNetUsers u ON e.UserId = u.Id
                             WHERE u.IsActive = 1) - COUNT(a.Id) AS RemainingEmployees
                        FROM
                            Attendance a
                        JOIN
                            Employees e ON a.EmployeeId = e.Id
                        JOIN
                            AspNetUsers u ON e.UserId = u.Id
                        WHERE
                            u.IsActive = 1
                            AND CAST(GETDATE() AS DATE) = CAST(a.PunchInTime AS DATE)";

            var result = await _context.Database
                   .SqlQueryRaw<AttendanceDTO>(sql).FirstOrDefaultAsync();

            return result;
        }

        public async Task<List<LeaveRequestDashboardDto>> GetManagerLeaveRequests()
        {
            try
            {
                var sql = @"
                   WITH LatestLeaveDates AS (
                            SELECT 
                                eld.EmployeeLeaveId,
                                MAX(eld.Date) AS LatestDate
                            FROM 
                                EmployeeLeaveDates eld
                            GROUP BY 
                                eld.EmployeeLeaveId
                        )
                        SELECT 
                            l.Id,
                            l.TotalDays AS LeaveCount,
                            lt.Name AS LeaveType,
                            e.Id AS EmployeeId,
                            u.Id AS UserId,
                            u.FullName,
                            l.HalfDayShift,
                            CASE 
                                WHEN l.HalfDayShift = 1 THEN 'First Half'
                                WHEN l.HalfDayShift = 2 THEN 'Second Half'
                                ELSE NULL
                            END AS HalfDayShiftName
                        FROM 
                            AspNetUsers u
                        INNER JOIN 
                            Employees e ON u.Id = e.UserId
                        INNER JOIN 
                            EmployeeLeaves l ON e.Id = l.EmployeeId
                        INNER JOIN 
                            LeaveTypes lt ON l.LeaveTypeId = lt.Id
                        LEFT JOIN (
                            SELECT 
                                LeaveId, 
                                ROW_NUMBER() OVER (PARTITION BY LeaveId ORDER BY Id DESC) AS RowNum
                            FROM 
                                EmployeeLeaveLogs
                        ) ell ON l.Id = ell.LeaveId AND ell.RowNum = 1
                        INNER JOIN 
                            LatestLeaveDates ld ON l.Id = ld.EmployeeLeaveId
                        WHERE 
                            CAST(ld.LatestDate AS DATE) >= CAST(GETDATE() AS DATE)
                            AND l.[Status] IN (1)
                        ORDER BY 
                            l.Id DESC
                        OFFSET 0 ROWS FETCH NEXT 3 ROWS ONLY;

                    ";

                var result = await _context.Database
                    .SqlQueryRaw<LeaveRequestDashboardDto>(sql).ToListAsync();
                return result;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<List<AssetRequestDashboardDto>> GetHRAssetRequestDashboardDto(string approverId)
        {
            try
            {
                var sql = @"
                SELECT 
                    a.Id AS AssetId,
                    ar.Id AS AssetRequestId,
                    a.Name AS AssetName,
                    a.Type as AssetType,
                    e.Id AS EmployeeId,
                    u.Id AS UserId,
                    u.FullName
                FROM
                    AspNetUsers u
                INNER JOIN
                    Employees e ON u.Id = e.UserId
                INNER JOIN
                    AssetRequests ar ON u.Id = ar.RequestedBy
                INNER JOIN
                    Assets a ON ar.AssetId = a.Id
                WHERE
                    ar.[Status] IN (1)
                    AND ar.[Approver] = @Approver
                    AND ar.[IsDeleted] = 0
                ORDER BY 
                    ar.Id DESC
                OFFSET 0 ROWS FETCH NEXT 3 ROWS ONLY";
                var assetRequestsParams = new List<SqlParameter>
            {
                new SqlParameter(@"Approver",approverId)
            };
                var assetRequests = await _context.Database
                         .SqlQueryRaw<AssetRequestDashboardDto>(sql, assetRequestsParams.ToArray())
                         .ToListAsync();
                return assetRequests;
            }
            catch (Exception e)
            {
                throw e;
            }

        }
        public async Task<List<AssetRequestDashboardDto>> GetManagerAssetRequestDashboardDto(string approverId)
        {
            try
            {
                var sql = @"
                SELECT 
                    a.Id AS AssetId,
                    ar.Id AS AssetRequestId,
                    a.Name AS AssetName,
                    a.Type as AssetType,
                    e.Id AS EmployeeId,
                    u.Id AS UserId,
                    u.FullName
                FROM
                    AspNetUsers u
                INNER JOIN
                    Employees e ON u.Id = e.UserId
                INNER JOIN
                    AssetRequests ar ON u.Id = ar.RequestedBy
                INNER JOIN
                    Assets a ON ar.AssetId = a.Id
                WHERE
                    ar.[Status] IN (0)
                    AND ar.[Approver] = @Approver
                    AND ar.[IsDeleted] = 0
                ORDER BY 
                    ar.Id DESC
                OFFSET 0 ROWS FETCH NEXT 3 ROWS ONLY";
                var assetRequestsParams = new List<SqlParameter>
            {
                new SqlParameter(@"Approver",approverId)
            };
                var assetRequests = await _context.Database
                         .SqlQueryRaw<AssetRequestDashboardDto>(sql, assetRequestsParams.ToArray())
                         .ToListAsync();
                return assetRequests;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public async Task<List<LeaveRequestDashboardDto>> GetHrLeaveRequests()
        {
            try
            {
                var sql = @"
                        WITH LatestLeaveDates AS (
                            SELECT 
                                eld.EmployeeLeaveId,
                                MAX(eld.Date) AS LatestDate
                            FROM 
                                EmployeeLeaveDates eld
                            GROUP BY 
                                eld.EmployeeLeaveId
                        )
                        SELECT 
                            l.Id,
                            l.TotalDays AS LeaveCount,
                            lt.Name AS LeaveType,
                            e.Id AS EmployeeId,
                            u.Id AS UserId,
                            u.FullName,
                            l.HalfDayShift,
                            CASE 
                                WHEN l.HalfDayShift = 1 THEN 'First Half'
                                WHEN l.HalfDayShift = 2 THEN 'Second Half'
                                ELSE NULL
                            END AS HalfDayShiftName
                        FROM 
                            AspNetUsers u
                        INNER JOIN 
                            Employees e ON u.Id = e.UserId
                        INNER JOIN 
                            EmployeeLeaves l ON e.Id = l.EmployeeId
                        INNER JOIN 
                            LatestLeaveDates ld ON l.Id = ld.EmployeeLeaveId
                        INNER JOIN 
                            LeaveTypes lt ON l.LeaveTypeId = lt.Id
                        WHERE 
                            CAST(ld.LatestDate AS DATE) >= CAST(GETDATE() AS DATE)
                            -- Only shows the leave requests that are pending or forwarded in the dashboard
                            AND l.[Status] IN (1, 2)
                        ORDER BY 
                            l.Id DESC
                        OFFSET 0 ROWS FETCH NEXT 3 ROWS ONLY;
                    ";

                var result = await _context.Database
                    .SqlQueryRaw<LeaveRequestDashboardDto>(sql).ToListAsync();
                return result;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<List<PunchInPunchOutDTO>> GetPunchInPunchOutDetails()
        {
            try
            {
                var sql =
                    @"SELECT 
	                a.Id,
	                a.PunchInTime,
	                a.PunchOutTime,
	                u.FullName as EmployeeName
	                From
	                    Attendance a
	                Inner Join
	                    Employees e on e.Id = a.EmployeeId
	                Inner Join
	                    AspNetUsers u on u.Id = e.UserId
	                Where
	                    CAST(a.PunchInTime AS DATE) = CAST(GETDATE() as DATE) 
	                    AND
	                    u.IsActive = 'true' 
                    ";
                var result = await _context.Database
                        .SqlQueryRaw<PunchInPunchOutDTO>(sql).ToListAsync();
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<PunchInPunchOutTimeDTO> GetPunchInPunchOutTime(string loggedInUserId)
        {
            try
            {
                var sql =@"SELECT 
	                CASE WHEN a.PunchInTime IS NULL THEN NULL ELSE a.PunchInTime END AS PunchInTime,
                    CASE WHEN a.PunchOutTime IS NULL THEN NULL ELSE a.PunchOutTime END AS PunchOutTime
	                FROM 
                        (SELECT @Employee AS UserId) AS u
                    LEFT JOIN 
                        Employees e ON e.UserId = u.UserId
                    LEFT JOIN 
                        Attendance a ON e.Id = a.EmployeeId 
                    AND CAST(a.PunchInTime AS DATE) = CAST(GETDATE() AS DATE)
	                    
                    ";
                var punchInPunchOutTimeParams = new List<SqlParameter>
                {
                    new SqlParameter(@"Employee",loggedInUserId)
                };
                var punchInPunchOutTime = await _context.Database
                         .SqlQueryRaw<PunchInPunchOutTimeDTO>(sql, punchInPunchOutTimeParams.ToArray())
                         .FirstAsync();
                return punchInPunchOutTime;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public async Task<List<DesignationWiseEmployee>> GetDesignationWiseEmployees()
        {
            try
            {
                var sql = @"
                    SELECT 
                        d.Type AS Designation, 
                        COALESCE(COUNT(e.Id), 0) AS NumberOfEmployee
                    FROM 
                        Designations d
                    LEFT JOIN 
                        Employees e ON d.Id = e.DesignationId
                    LEFT JOIN
                        AspNetUsers u ON e.UserId = u.Id
                    WHERE 
                        d.IsDeleted = 0
                        AND (u.IsActive = 1 OR u.Id IS NULL)
                    GROUP BY 
                        d.Type";
                var dashboardData = await _context.Database
                    .SqlQueryRaw<DesignationWiseEmployee>(sql)
                    .ToListAsync();

                return dashboardData;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}

