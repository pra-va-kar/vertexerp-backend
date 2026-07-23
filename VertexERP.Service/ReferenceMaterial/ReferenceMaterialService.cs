using Microsoft.EntityFrameworkCore;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.ReferenceMaterial
{
    public class ReferenceMaterialService : IReferenceMaterialService
    {
        private readonly IReferenceMaterialCompletionTrackingRepository _referenceMaterialCompletionTrackingRepository;
        private readonly IReferenceMaterialRepository _referenceMaterialRepository;
        private readonly IEmployeeRepository _employeeRepository;
        public ReferenceMaterialService(IReferenceMaterialCompletionTrackingRepository referenceMaterialCompletionTrackingRepository, IReferenceMaterialRepository referenceMaterialRepository, IEmployeeRepository employeeRepository)
        {
            _referenceMaterialCompletionTrackingRepository = referenceMaterialCompletionTrackingRepository;
            _referenceMaterialRepository = referenceMaterialRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task SaveReferenceMaterialTracking(ReferenceMaterialCompletionStatus status, Guid userId)
        {
            var existingEmployee = (await _employeeRepository.FindByCondition(x => x.UserId == userId.ToString()))
                .FirstOrDefault();
            var existingReferenceMaterialId = (await _referenceMaterialRepository.FindByCondition(x => x.DepartmentId == existingEmployee.DepartmentId))
                .Select(x => x.Id)
                .FirstOrDefault();

            if (existingEmployee == null || existingEmployee.DepartmentId == null) throw new BadRequestException("Invalid User");

            var existingReferenceMaterialCompleteTracking = (await _referenceMaterialCompletionTrackingRepository
                .FindByCondition(x => x.EmployeeId == existingEmployee.Id && x.ReferenceMaterialId == existingReferenceMaterialId)).ToList();

            if (status == ReferenceMaterialCompletionStatus.Completed && !existingReferenceMaterialCompleteTracking.Any(x => x.CompletionStatus == ReferenceMaterialCompletionStatus.InProgress)) throw new BadRequestException("You should first view the reference material before accepting");

            if (existingReferenceMaterialCompleteTracking.Any(x => x.CompletionStatus == status)) throw new BadRequestException($"You have already marked the reference material as {status.DisplayString()}");


            var referenceMaterialCompletionTracking = new ReferenceMaterialCompletionTracking
            {
                EmployeeId = existingEmployee.Id,
                ReferenceMaterialId = existingReferenceMaterialId,
                CompletionStatus = status,
                CreatedOn = DateTimeOffset.UtcNow,
                CreatedBy = userId.ToString(),
            };
            if (status == ReferenceMaterialCompletionStatus.Completed)
            {
                existingEmployee.IsReferenceMaterialCompleted = true;
                await _employeeRepository.Update(existingEmployee);
                await _employeeRepository.SaveChanges();
            }
            await _referenceMaterialCompletionTrackingRepository.Create(referenceMaterialCompletionTracking);
            await _referenceMaterialCompletionTrackingRepository.SaveChanges();
        }
        
        
        public async Task SaveReferenceMaterial(List<ReferenceMaterialDto> materials, string userId)
        {
            foreach (var material in materials)
            {
                if (!string.IsNullOrWhiteSpace(material.Link))
                {
                    var existing = (await _referenceMaterialRepository.FindByCondition(x => x.DepartmentId == material.DepartmentId)).FirstOrDefault();
                    if (existing?.Id > 0)
                    {
                        existing.Link = material.Link;
                        await _referenceMaterialRepository.Update(existing);
                    }
                    else
                    {
                        existing = new Domain.Entities.ReferenceMaterial
                        {
                            DepartmentId = material.DepartmentId,
                            Link = material.Link,
                            CreatedOn = DateTimeOffset.UtcNow,
                            CreatedBy = userId,
                        };
                        await _referenceMaterialRepository.Create(existing);
                    }
                }
            }
            await _referenceMaterialRepository.SaveChanges();
        }



        public async Task<ReferenceMaterialResponseDto?> GetReferenceMaterial(string userId)
        {
            var existingEmployee = (await _employeeRepository.FindByCondition(x => x.UserId == userId)).FirstOrDefault();
            if (existingEmployee == null || existingEmployee.DepartmentId == null) throw new BadRequestException("Invalid User");
            return (await _referenceMaterialRepository
                .FindByCondition(x => x.DepartmentId == existingEmployee.DepartmentId))
                .Include(x => x.Department)
                .Select(x => new ReferenceMaterialResponseDto
                {
                    DepartmentId = x.DepartmentId,
                    Link = x.Link,
                    DepartmentName = x.Department.DepartmentName,
                }).FirstOrDefault();
        }

        public Task<ReferenceMaterialDetailedResponseDto> GetAllReferenceMaterialDetailedResponse(string filterQuery = null, int pageSize = 10, int pageCount = 1)
        {
            return _referenceMaterialRepository.GetReferenceMaterials(filterQuery, pageSize, pageCount);
        }

        public Task<ReferenceMaterialTrackingDetailedResponseDto> GetReferenceMaterialTracking(string filterQuery = null, int pageSize = 10, int pageCount = 1)
        {
            return _referenceMaterialRepository.GetReferenceMaterialTracking(filterQuery, pageSize, pageCount);
        }
    }
}
