using VertexERP.Domain.Response;

namespace VertexERP.Service.Attendance
{
    public interface IAttendanceService
    {
        Task RecordAttendance(string userId,string? remarks, List<string> errors);
        Task<(List<EmployeeAttendanceResponse> Employees, int TotalCount)> GetEmployeesAttendanceAsync(DateOnly filterDate, string? filterQuery = null,  int? pageSize = 10, int? pageCount = 1);
        Task<AttendanceResponse> GetById(int Id, DateOnly? FromDate, DateOnly? ToDate);
        string GenerateHtmlContent(AttendanceResponse response, DateOnly fromDate, DateOnly toDate, List<Time> records);
        Task<byte[]> GeneratePdfFromExternalApi(string htmlContent);
    }
}
