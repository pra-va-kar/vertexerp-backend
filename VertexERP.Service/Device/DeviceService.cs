using Amazon.Runtime.Internal.Util;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Service.EmployeeService;

namespace VertexERP.Service.Device
{
    public class DeviceService : IDeviceService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IBiometricSyncLogRepository _biometricSyncLogRepository;
        private readonly IAttendanceRepository _attendanceRepository;
        public DeviceService(IEmployeeRepository employeeRepository, IBiometricSyncLogRepository biometricSyncLogRepository, IAttendanceRepository attendanceRepository)
        {
            _employeeRepository = employeeRepository;
            _biometricSyncLogRepository = biometricSyncLogRepository;
            _attendanceRepository = attendanceRepository;

        }
        public async Task StoreAttendance(List<LogEntryDto> logs)
        {
            var latestSyncLog =  await (await _biometricSyncLogRepository.FindAll()).OrderByDescending(log => log.DateTime).FirstOrDefaultAsync();
            DateTime? latestSyncTime = latestSyncLog?.DateTime;

            var filteredLogs = latestSyncTime.HasValue
                ? logs.Where(log => log.LogTime > latestSyncTime.Value).ToList()
                : logs;

            if (!filteredLogs.Any())
            {
                Console.WriteLine("No new logs to process.");
                return;
            }

            var enrollNumbers = filteredLogs.Select(log => (int)log.EnrollNumber).Distinct();
            var employees = await _employeeRepository.GetByEnrollNumbersAsync(enrollNumbers);

            var employeeDictionary = employees.ToDictionary(e => e.EnrollId.Value);

            var groupedLogs = filteredLogs
                .Where(log => employeeDictionary.ContainsKey((int)log.EnrollNumber))
                .GroupBy(log => new
                {
                    EnrollNumber = log.EnrollNumber,
                    LogDate = log.LogTime.Date
                });

            DateTime latestLogTime = DateTime.MinValue;

            foreach (var group in groupedLogs)
            {
                var logsForDate =  group.OrderBy(log => log.LogTime).ToList();
                var punchInTime =  logsForDate.First().LogTime;
                var punchOutTime = logsForDate.Last().LogTime;

                if (!employeeDictionary.TryGetValue((int)group.Key.EnrollNumber, out var employee))
                {
                    continue; 
                }

                var existingAttendance = await _attendanceRepository.GetAttendanceByEmployeeAndDateAsync(employee.Id, group.Key.LogDate);

                if (existingAttendance == null)
                {
                    var attendance = new Domain.Entities.Attendance
                    {
                        EmployeeId = employee.Id,
                        PunchInTime = punchInTime,
                        PunchOutTime = punchInTime == punchOutTime ? null : punchOutTime
                    };

                    await _attendanceRepository.Create(attendance);
                }
                else
                {
                    if (existingAttendance.PunchOutTime == null || (punchOutTime > existingAttendance.PunchOutTime && existingAttendance.PunchInTime != punchOutTime))
                    {
                        existingAttendance.PunchOutTime = punchOutTime;
                        await _attendanceRepository.Update(existingAttendance);
                    }
                }
                latestLogTime = punchOutTime > latestLogTime ? punchOutTime : latestLogTime;
            }

            await _attendanceRepository.SaveChanges();
            if (latestLogTime > DateTime.MinValue)
            {
                var biometricSyncLog = new Domain.Entities.BiometricSyncLog
                {
                    DateTime = latestLogTime
                };

                await _biometricSyncLogRepository.Create(biometricSyncLog);
                await _biometricSyncLogRepository.SaveChanges();
            }
        }











    }
}
