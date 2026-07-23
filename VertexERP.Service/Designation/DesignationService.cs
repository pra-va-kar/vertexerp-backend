using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;

namespace VertexERP.Service.Designation
{
    public class DesignationService : IDesignationService
    {
        private readonly IDesignationRepository _designationRepository;

        public DesignationService(IDesignationRepository designationRepository)
        {
            _designationRepository = designationRepository;
        }
        public async Task<string> Create(DesignationDTO designationDTO, string loggedInUserId)
        {
            var designation = new Domain.Entities.Designation()
            {
                Type = designationDTO.Designation,
                CreatedBy = loggedInUserId,
                CreatedOn = DateTimeOffset.Now
            };
            await _designationRepository.Create(designation);
            await _designationRepository.SaveChanges();
            return ($"{designation.Type} designation has been created.");
        }
        public async Task<string> Delete(int Id, string loggedInUserId)
        {
            var designation = (await _designationRepository.FindByCondition(x => x.Id == Id && x.IsDeleted == false)).FirstOrDefault();
            if (designation == null)
            {
                return ("Designation not found.");
            }
            designation.IsDeleted = true;
            designation.UpdatedBy = loggedInUserId;
            designation.UpdatedOn = DateTimeOffset.Now;
            await _designationRepository.Update(designation);
            await _designationRepository.SaveChanges();
            return ($"{designation.Type} has been deleted.");

        }

        public async Task<PagedList<DesignationResponse>> FilterDesignation(BaseFilter filter)
        {
            var designation = await _designationRepository.FindByCondition(c => !c.IsDeleted);
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                designation = designation.Where(x => x.Type.ToLower().Contains(filter.SearchTerm.ToLower()));
            }
            int recordsTotal = designation?.Count() ?? 0;
            var filteredData = designation?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize)?.Take(filter.PageSize).Select(x => new DesignationResponse
            {
                Id = x.Id,
                Designation = x.Type,
            }).ToList();

            return new PagedList<DesignationResponse>(filteredData, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task<DesignationResponse> GetById(int Id)
        {
            var designation = (await _designationRepository.FindByCondition(x => x.Id == Id && x.IsDeleted == false)).FirstOrDefault() ?? throw new Exception("Designation not found.");
            return new DesignationResponse
            {
                Id = designation.Id,
                Designation = designation.Type,
            };
        }

        public async Task<DesignationResponse> Update(DesignationResponse dto, string loggedInUserId)
        {
            var designation = _designationRepository.FindByCondition(x => x.Id == dto.Id && x.IsDeleted == false).Result.FirstOrDefault();
            if (designation == null)
            {
                throw new KeyNotFoundException("Designation not found.");
            }
            designation.Type = dto.Designation;
            designation.UpdatedBy = loggedInUserId;
            designation.UpdatedOn = DateTimeOffset.Now;
            await _designationRepository.Update(designation);
            await _designationRepository.SaveChanges();
            return new DesignationResponse
            {
                Id = dto.Id,
                Designation = dto.Designation,
            };
        }

    }
}
