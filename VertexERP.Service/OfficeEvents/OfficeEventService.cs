using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.OfficeEvents
{
    public class OfficeEventService : IOfficeEventService
    {
        private readonly IFiscalYearRepository _fiscalYearRepository;
        private readonly IOfficeEventRepository _officeEventRepository;
        private readonly IMapper _mapper;

        public OfficeEventService(IFiscalYearRepository fiscalYearRepository, IOfficeEventRepository officeEventRepository, IMapper mapper)
        {
            _fiscalYearRepository = fiscalYearRepository;
            _officeEventRepository = officeEventRepository;
            _mapper = mapper;
        }

        public async Task<List<OfficeEventResponse>> GetOfficeEvents()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var fiscalYear = await(await _fiscalYearRepository.FindByCondition(fy => fy.StartDate <= today && fy.EndDate >= today)).FirstOrDefaultAsync();

            if(fiscalYear == null)
            {
                throw new InvalidOperationException("No fiscal year found for today's date.");
            }

            var officeEvents = await (await _officeEventRepository.FindByCondition(evt => evt.Date >= fiscalYear.StartDate && evt.Date <= fiscalYear.EndDate)).ToListAsync();

            var officeEventResponse = officeEvents
                .GroupBy(evt => evt.Date)
                .Select(group => new OfficeEventResponse
                {
                    Date = group.Key,
                    OfficeEvents = group.Select(evt => new OfficeEventTitle
                    {
                        Title = evt.Title,
                        Remarks = evt.Remarks,
                    }).ToList()
                }).ToList();

            return officeEventResponse;
        }

        public async Task AddOrEditOfficeEvent(List<OfficeEventDto> officeEvents, List<string> errors)
        {
            var duplicateOfficeEvents = officeEvents
                .GroupBy( x => new {x. Title, x.Date})
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToList();

            foreach (var duplicateOfficeEvent in duplicateOfficeEvents)
            {
                errors.Add($"Duplicate Office Event Found: {duplicateOfficeEvent}");
            }

            foreach(var officeEvent in officeEvents)
            {
                var existingOfficeEvent = (await _officeEventRepository.FindByCondition(evt => evt.Date == officeEvent.Date && evt.Title.ToLower() == officeEvent.Title.ToLower())).FirstOrDefault();
                if (existingOfficeEvent != null)
                {
                    errors.Add($"Office Event Title cannot be same for the same day. {officeEvent.Title}");
                }
                if(officeEvent.Date < DateOnly.FromDateTime(DateTime.Now))
                {
                    errors.Add($"Cannot add holiday allocation for past dates. {officeEvent.Date}");
                }
                if(errors.Count == 0)
                {
                    await _officeEventRepository.AddRange(_mapper.Map<List<OfficeEvent>>(officeEvents));
                    await _officeEventRepository.SaveChanges();
                }
            }
        }

        public async Task DeleteOfficeEvent(DateOnly date, List<string> errors)
        {
            var existingOfficeEvents = await (await _officeEventRepository.FindByCondition(evt => evt.Date == date)).ToListAsync();

            if(existingOfficeEvents != null)
            {
                _officeEventRepository.DeleteRange(_mapper.Map<List<OfficeEvent>>(existingOfficeEvents));
                await _officeEventRepository.SaveChanges();
            }
            else
            {
                errors.Add("Office Event does not exist for " + date);
            }
        }
    }
}
