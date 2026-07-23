using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.HolidayAllocations
{
    public class HolidayAllocationService : IHolidayAllocationService
    {
        private readonly IHolidayAllocationRepository _holidayAllocationRepository;
        private readonly IOfficeEventRepository _officeEventsRepository;
        private readonly IFiscalYearRepository _fiscalYearRepository;
        private readonly IMapper _mapper;
        public HolidayAllocationService(IHolidayAllocationRepository holidayAllocationRepository, IFiscalYearRepository fiscalYearRepository, IOfficeEventRepository officeEventsRepository, IMapper mapper)
        {
            _holidayAllocationRepository = holidayAllocationRepository;
            _fiscalYearRepository = fiscalYearRepository;
            _officeEventsRepository = officeEventsRepository;
            _mapper = mapper;
        }

        public async Task AddHolidayAllocation(List<HolidayAllocationDto> holidayAllocations, List<string> errors)
        {
            var duplicateHolidays = holidayAllocations
            .GroupBy(x => new { x.Title, x.Date })
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();

            foreach (var duplicateHoliday in duplicateHolidays)
            {
                errors.Add($"Duplicate holiday allocation found: {duplicateHoliday}");
            }
            foreach (var item in holidayAllocations)
            {
                var existingHoliday = (await _holidayAllocationRepository.FindByCondition(x => x.Date == item.Date && x.Title.ToLower() == item.Title.ToLower())).FirstOrDefault();
                if (existingHoliday != null)
                {
                    errors.Add($"Holiday name cannot be same for the same day. {item.Title}");
                }
                if(item.Date < DateOnly.FromDateTime(DateTime.Now))
                {
                    errors.Add("Cannot add holiday allocation for past dates." + item.Date);
                }
                var dayOfWeek = item.Date.DayOfWeek;
                if (dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
                {
                    errors.Add("Cannot add holiday allocation for weekends: " + item.Date);
                }
            }
            if(errors.Count == 0)
            {   
                await _holidayAllocationRepository.AddRange(_mapper.Map<List<HolidayAllocation>>(holidayAllocations));
                await _holidayAllocationRepository.SaveChanges();
            }
        }

        public async Task DeleteHolidayAllocation(DateOnly date, List<string> errors)
        {
            var existingHoliday = await (await _holidayAllocationRepository.FindByCondition(x => x.Date == date)).FirstOrDefaultAsync();
            if(existingHoliday != null)
            {
                await _holidayAllocationRepository.Delete(existingHoliday);
                await _holidayAllocationRepository.SaveChanges();
            }
            else
            {
                errors.Add("Holiday allocation does not exist for " + date);
            }
        }


        public  async  Task<List<HolidayAndOfficeEventResponse>> GetHolidayAllocationsAndOfficeEvents()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var fiscalYear = await ((await _fiscalYearRepository.FindByCondition(fy => fy.StartDate <= today && fy.EndDate >= today)).FirstOrDefaultAsync());

            if (fiscalYear == null)
            {
                throw new InvalidOperationException("No fiscal year found for today's date.");
            }

            var holidays = await (await _holidayAllocationRepository.FindByCondition(ha => ha.Date >= fiscalYear.StartDate && ha.Date <= fiscalYear.EndDate)).OrderBy(ha => ha.Date).ToListAsync();
            var officeEvents = await (await _officeEventsRepository.FindByCondition(e => e.Date >= fiscalYear.StartDate && e.Date <= fiscalYear.EndDate)).OrderBy(e => e.Date).ToListAsync();

            var holidayAndOfficeEventResponses = holidays
            .Select(h => new
            {
                Date = h.Date,
                Title = h.Title,
                Remarks = h.Remarks,
                Type = "Holiday"
            })
            .Concat(officeEvents.Select(e => new
            {
                Date = e.Date,
                Title = e.Title,
                Remarks = e.Remarks,
                Type = "OfficeEvent"
            }))
            .GroupBy(e => e.Date)
            .Select(group => new HolidayAndOfficeEventResponse
            {
                Date = group.Key,
                HolidayAndOfficeEventTypes = group
                    .Select(e => new EventType
                    {
                        Title = e.Title,
                        Type = e.Type,
                        Remarks = e.Remarks
                    }).ToList()
            }).ToList();


            return holidayAndOfficeEventResponses;
        }

        public async Task UpdateHolidayAllocation(HolidayAllocationUpdateDto dto, List<string> errors)
        {
            var existingHoliday = await (await _holidayAllocationRepository.FindByCondition(x => x.Date == dto.Date)).FirstOrDefaultAsync();
            if (existingHoliday != null)
            {
                existingHoliday.Title = dto.Title ?? existingHoliday.Title;
                existingHoliday.Remarks = dto.Remarks ?? existingHoliday.Remarks;
                await _holidayAllocationRepository.Update(existingHoliday);
                await _holidayAllocationRepository.SaveChanges();
            }
            else
            {
                errors.Add("Holiday allocation does not exist for " + dto.Date);
            }
        }
    }
}
 