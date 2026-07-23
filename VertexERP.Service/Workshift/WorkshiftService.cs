using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.Workshift
{
    public class WorkshiftService : IWorkshiftService
    {
        private readonly IWorkShiftRepository _workShiftRepository;

        public WorkshiftService(IWorkShiftRepository workShiftRepository)
        {
            _workShiftRepository = workShiftRepository;
        }

        public async Task CreateWorkshift(WorkshiftDto workshiftDto, List<string> errors)
        {
            try
            {
                var workshift = new Domain.Entities.Workshift
                {
                    Name = workshiftDto.Name,
                    StartTime = workshiftDto.StartTime,
                    EndTime = workshiftDto.EndTime
                };

                await _workShiftRepository.Create(workshift);
                await _workShiftRepository.SaveChanges();
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }
        }

        public async Task DeleteWorkshift(int id, List<string> errors)
        {
            try
            {
                var workshift = await (await _workShiftRepository.FindByCondition(x=> x.Id == id)).FirstOrDefaultAsync();

                if (workshift == null || workshift.IsDeleted)
                {
                    errors.Add("Workshift not found or already deleted.");
                    return;
                }

                workshift.IsDeleted = true;
                workshift.UpdatedOn = DateTimeOffset.Now;

                await _workShiftRepository.Update(workshift);
                await _workShiftRepository.SaveChanges();
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }
        }

        public async Task UpdateWorkshift(int id, UpdateWorkshiftDto workshiftDto, List<string> errors)
        {
            try
            {
                var workshift = await (await _workShiftRepository.FindByCondition(x => x.Id == id)).FirstOrDefaultAsync();

                if (workshift == null || workshift.IsDeleted)
                {
                    errors.Add("Workshift not found or deleted.");
                    return;
                }

                workshift.Name = workshiftDto.Name ?? workshift.Name;
                workshift.StartTime = workshiftDto.StartTime ?? workshift.StartTime;
                workshift.EndTime = workshiftDto.EndTime ?? workshift.EndTime;
                workshift.UpdatedOn = DateTimeOffset.Now;

                await _workShiftRepository.Update(workshift);
                await _workShiftRepository.SaveChanges();
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }
        }

        public async Task<DetailWorkshiftDto> GetWorkshift(int id, List<string> errors)
        {
            try
            {
                var workshift = await (await _workShiftRepository.FindByCondition(x => x.Id == id)).FirstOrDefaultAsync();

                if (workshift == null || workshift.IsDeleted)
                {
                    errors.Add("Workshift not found or deleted.");
                    return null;
                }

                return new DetailWorkshiftDto
                {
                    Id = workshift.Id,
                    Name = workshift.Name,
                    StartTime = workshift.StartTime,
                    EndTime = workshift.EndTime
                };
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
                return null;
            }
        }

        public async Task<List<DetailWorkshiftDto>> GetWorkshifts(List<string> errors)
        {
            try
            {
                var workshifts = await _workShiftRepository.FindAll();

                return workshifts
                    .Where(ws => !ws.IsDeleted)
                    .Select(ws => new DetailWorkshiftDto
                    {
                        Id= ws.Id,
                        Name = ws.Name,
                        StartTime = ws.StartTime,
                        EndTime = ws.EndTime
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
                return new List<DetailWorkshiftDto>();
            }
        }
    }

}
