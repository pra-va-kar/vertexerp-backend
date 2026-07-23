using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using VertexERP.Common.Extension;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;

namespace VertexERP.Service.Attendance
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IEmployeeRepository _employeeService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHolidayAllocationRepository _holidayAllocationRepository;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IConfiguration _configuration;
        private readonly IEmployeeLeaveDatesRepository _employeeLeaveDatesRepository;

        public AttendanceService(IAttendanceRepository attendanceRepository, IEmployeeRepository employeeService, UserManager<ApplicationUser> userManager,
            IHolidayAllocationRepository holidayAllocationRepository, IHostingEnvironment hostingEnvironment, IConfiguration configuration,
            IEmployeeLeaveDatesRepository employeeLeaveDatesRepository)
        {
            this._attendanceRepository = attendanceRepository;
            this._employeeService = employeeService;
            this._userManager = userManager;
            _holidayAllocationRepository = holidayAllocationRepository;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;
            _employeeLeaveDatesRepository = employeeLeaveDatesRepository;
        }

        public async Task<(List<EmployeeAttendanceResponse> Employees, int TotalCount)> GetEmployeesAttendanceAsync(DateOnly filterDate, string? filterQuery = null, int? pageSize = 10, int? pageCount = 1)
        {
            return await _attendanceRepository.GetEmployeesAttendanceAsync(filterDate, filterQuery, pageSize, pageCount);
        }

        public async Task RecordAttendance(string userId, string? remarks, List<string> errors)
        {
            var _employee = await (await _employeeService.FindByCondition(x => x.UserId == userId)).FirstOrDefaultAsync();

            if (_employee == null)
            {
                errors.Add("Employee not found");
                return;
            }
            var today = DateTimeOffset.UtcNow.Date;
            var _attendance = await (await _attendanceRepository.FindByCondition(x => x.EmployeeId == _employee.Id && x.PunchInTime.Value.Date == today)).FirstOrDefaultAsync();
            if (_attendance != null)
            {
                if (_attendance.PunchOutTime.HasValue)
                {
                    errors.Add("Punch out already recorded for today");
                    return;
                }
                _attendance.PunchOutTime = DateTimeOffset.UtcNow;
                if (remarks != null)
                    _attendance.PunchOutRemarks = remarks;
                await _attendanceRepository.Update(_attendance);
                await _attendanceRepository.SaveChanges();
                return;
            }
            var punch = new Domain.Entities.Attendance
            {
                PunchInRemarks = remarks,
                EmployeeId = _employee.Id,
                PunchInTime = DateTimeOffset.UtcNow
            };
            await _attendanceRepository.Create(punch);
            await _attendanceRepository.SaveChanges();
        }
        public async Task<AttendanceResponse> GetById(int Id, DateOnly? FromDate, DateOnly? ToDate)
        {
            var employee = (await _employeeService.FindByCondition(x => x.Id == Id)).Include(x => x.Department).Include(x => x.Designation).FirstOrDefault() ?? throw new Exception("Employee not found.");
            var user = await _userManager.FindByIdAsync(employee.UserId) ?? throw new Exception("User not found.");
            if (FromDate != null && FromDate < employee.DateOfJoining)
            {
                throw new Exception("From date cannot be less than the joining date.");
            }
            if (ToDate != null && ToDate > DateOnly.FromDateTime(DateTime.Now))
            {
                throw new Exception("To date cannot be future date.");
            }
            var allAttendances = (await _attendanceRepository
                      .FindByCondition(x => x.EmployeeId == employee.Id && x.PunchInTime.HasValue))
                      .OrderByDescending(x => x.PunchOutTime.HasValue)
                      .ThenByDescending(x => x.PunchOutTime)
                      .ThenByDescending(x => x.PunchInTime)
                      .ToList();
            var attendances = new List<Domain.Entities.Attendance>();
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;
            if (FromDate == null && ToDate == null)
            {
                attendances = (allAttendances.Where(x => x.PunchInTime.Value.Year == currentYear && x.PunchInTime.Value.Month == currentMonth))
                                    .OrderByDescending(x => x.PunchOutTime.HasValue)
                                      .ThenByDescending(x => x.PunchOutTime)
                                      .ThenByDescending(x => x.PunchInTime)
                                    .ToList() ?? throw new Exception("Attendance not found.");
            }
            else
            {
                attendances = allAttendances.Where(x =>
                    DateOnly.FromDateTime(x.PunchInTime.Value.DateTime) >= FromDate &&
                    (!x.PunchOutTime.HasValue || DateOnly.FromDateTime(x.PunchOutTime.Value.DateTime) <= ToDate))
                    .ToList();
            }
            var holidays = (await _holidayAllocationRepository.FindByCondition(h => (FromDate == null || h.Date >= FromDate) && (ToDate == null || h.Date <= ToDate)))
                .Select(h => h.Date)
                .ToList();
            var attendanceRecords = new List<Time>();
            var firstDateOfMonth = new DateOnly(DateTime.Now.Year, currentMonth, 1);
            var startDate = FromDate ?? firstDateOfMonth;
            var endDate = ToDate ?? DateOnly.FromDateTime(DateTime.Now);
            var employeeLeaveDates = (await _employeeLeaveDatesRepository.FindByCondition(e => e.Date >= startDate && e.Date <= endDate))
                .Include(e => e.EmployeeLeave)
                .Where(e => e.EmployeeLeave.EmployeeId == employee.Id && e.EmployeeLeave.Status == Domain.Enum.LeaveStatus.Approved)
                .Select(e => e.Date).ToList();
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday || holidays.Contains(date))
                {
                    continue;
                }
                if (employeeLeaveDates.Contains(date))
                {
                    continue;
                }
                var attendance = attendances.FirstOrDefault(x =>
                    DateOnly.FromDateTime(x.PunchInTime.Value.DateTime) == date);
                if (attendance != null)
                {
                    if (attendance.PunchInTime.HasValue && attendance.PunchOutTime.HasValue)
                    {
                        TimeOnly punchIn = TimeOnly.FromDateTime(attendance.PunchInTime.Value.DateTime);
                        TimeOnly punchOut = TimeOnly.FromDateTime(attendance.PunchOutTime.Value.DateTime);
                        attendanceRecords.Add(new Time
                        {
                            Day = date.DayOfWeek.ToString(),
                            PunchInTime = attendance.PunchInTime.Value,
                            PunchOutTime = attendance.PunchOutTime,
                            TotalHoursWorked = (punchOut - punchIn).ToString(@"hh\:mm") + " " + "hrs",
                            Status = ((punchOut - punchIn) >= TimeSpan.FromHours(6)) ? "Present" : "Absent",
                            Date = date,
                        });
                        continue;
                    }
                    attendanceRecords.Add(new Time
                    {
                        Day = date.DayOfWeek.ToString(),
                        PunchInTime = attendance.PunchInTime.HasValue ? attendance.PunchInTime.Value : null,
                        PunchOutTime = attendance.PunchOutTime.HasValue ? attendance.PunchOutTime.Value : null,
                        Status = "Absent",
                        TotalHoursWorked = null,
                        Date = date,
                    });
                }
                else
                {
                    attendanceRecords.Add(new Time
                    {
                        Day = date.DayOfWeek.ToString(),
                        PunchInTime = null,
                        PunchOutTime = null,
                        Status = "Absent",
                        TotalHoursWorked = null,
                        Date = date,
                    });
                }
            }
            var sortedRecords = attendanceRecords.Where(ar => ar.Date >= employee.DateOfJoining).OrderByDescending(x => x.Date).ToList();
            return new AttendanceResponse
            {
                Name = user.FullName,
                Department = employee.Department.DepartmentName,
                Designation = employee.Designation.Type,
                AttendanceRecords = sortedRecords
            };
        }
        public string GenerateHtmlContent(AttendanceResponse response, DateOnly fromDate, DateOnly toDate, List<Time> records)
        {
            string templatePath = Path.Combine(_hostingEnvironment.ContentRootPath, "EmailTemplates", "AttendanceReport.html");
            string template = System.IO.File.ReadAllText(templatePath);
            int serialNumber = 1;
            var tableRows = new StringBuilder();
            foreach (var record in records)
            {
                string date = GetFormattedDate(record.Date);
                var punchIn = record.PunchInTime.HasValue ? TimeOnly.FromDateTime(record.PunchInTime.Value.DateTime).ToString() : "";
                var punchOut = record.PunchOutTime.HasValue ? TimeOnly.FromDateTime(record.PunchOutTime.Value.DateTime).ToString() : "";
                tableRows.Append("<tr>")
                         .Append(AddTableCell(date))
                         .Append(AddTableCell(record.Day.ToString()))
                         .Append(AddTableCell(punchIn))
                         .Append(AddTableCell(punchOut))
                         .Append(AddTableCell(record.Status))
                         .Append(AddTableCell(record.TotalHoursWorked))
                         .Append("</tr>");
                serialNumber++;

            }
            string formattedFromDate = GetFormattedDate(fromDate);
            string formattedToDate = GetFormattedDate(toDate);
            string imagePath = Path.Combine(_hostingEnvironment.WebRootPath, "logo", "logoVertical.png");
            string base64Image = ConvertImageToBase64(imagePath);
            string imageDataUrl = $"data:image/png;base64,{base64Image}";
            string htmlContent = template.Replace("{{TableRows}}", tableRows.ToString())
                                         .Replace("{{EmployeeName}}", response.Name)
                                         .Replace("{{FromDate}}", formattedFromDate)
                                         .Replace("{{ToDate}}", formattedToDate)
                                         .Replace("cid:logo", imageDataUrl);

            return htmlContent;
        }

        private string GetFormattedDate(DateOnly date)
        {
            DateConverter converter = new EnglishDateConverter();
            var dateSplit = date.ToString().Split("/");
            int dateMonth = int.Parse(dateSplit[0]);
            int dateDay = int.Parse(dateSplit[1]);
            int dateYear = int.Parse(dateSplit[2]);
            string dateMonthName = converter.GetMonthName(dateMonth);
            string suffix = GetOrdinalSuffix(dateDay);
            string formattedDate = $"{dateDay}{suffix} {dateMonthName}, {dateYear}";
            return formattedDate;
        }
        private string GetOrdinalSuffix(int day)
        {
            if (day >= 11 && day <= 13) return "th"; // Special case for 11th, 12th, 13th
            return (day % 10) switch
            {
                1 => "st",
                2 => "nd",
                3 => "rd",
                _ => "th"
            };
        }
        private string AddTableCell(string cellText)
        {
            return $"<td>{cellText}</td>";
        }
        public async Task<byte[]> GeneratePdfFromExternalApi(string htmlContent)
        {
            using (HttpClient client = new HttpClient())
            {
                var pdfApiUrl = _configuration["PDFExportUrl"] + "pdf";
                var payload = new { htmlBody = htmlContent };
                var jsonContent = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json"
                );

                HttpResponseMessage response = await client.PostAsync(pdfApiUrl, jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsByteArrayAsync();
                }

                return null;
            }
        }
        private string ConvertImageToBase64(string imagePath)
        {
            if (System.IO.File.Exists(imagePath))
            {
                byte[] imageBytes = System.IO.File.ReadAllBytes(imagePath);
                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
            return string.Empty;
        }
    }
}

