using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;

namespace VertexERP.Service.Department
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }
        public async Task<string> Create(DepartmentDTO departmentDTO, string loggedInUserId)
        {
            var department = new Domain.Entities.Department()
            {
                DepartmentName = departmentDTO.DepartmentName,
                Alias = departmentDTO.Alias,
                CreatedBy = loggedInUserId,
                CreatedOn = DateTime.Now
            };
            await _departmentRepository.Create(department);
            await _departmentRepository.SaveChanges();
            return ($"{department.DepartmentName} department has been created.");
        }

        public async Task<string> Delete(int Id, string loggedInUserId)
        {
            var department = (await _departmentRepository.FindByCondition(x => x.Id == Id && x.IsDeleted == false)).FirstOrDefault();
            if (department == null)
            {
                return ("Department Not Found");
            }
            department.IsDeleted = true;
            department.UpdatedBy = loggedInUserId;
            department.UpdatedOn = DateTimeOffset.Now;
            await _departmentRepository.Update(department);
            await _departmentRepository.SaveChanges();
            return ($"{department.DepartmentName} has been deleted.");

        }

        public async Task<PagedList<DepartmentResponse>> FilterDepartment(BaseFilter filter)
        {
            var department = await _departmentRepository.FindByCondition(c => !c.IsDeleted);
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                department = department.Where(x => x.DepartmentName.ToLower().Contains(filter.SearchTerm.ToLower()));
            }
            int recordsTotal = department?.Count() ?? 0;
            var filteredData = department?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize)?.Take(filter.PageSize).Select(x => new DepartmentResponse
            {
                 Id = x.Id,
                 DepartmentName = x.DepartmentName,
                 Alias = x.Alias
            }).ToList();
            return new PagedList<DepartmentResponse>(filteredData, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task<DepartmentResponse> GetById(int Id)
        {
            var department = (await _departmentRepository.FindByCondition(x => x.Id == Id && x.IsDeleted == false)).FirstOrDefault() ?? throw new Exception("Department not found.");
            return new DepartmentResponse
            {
                Id = department.Id,
                DepartmentName = department.DepartmentName,
                Alias = department.Alias,
            };
        }

        public async Task<DepartmentResponse> Update(DepartmentResponse dto, string loggedInUserId)
        {
            var department = _departmentRepository.FindByCondition(x => x.Id == dto.Id && x.IsDeleted == false).Result.FirstOrDefault();
            if(department == null)
            {
                throw new KeyNotFoundException("Department not found.");
            }
            department.DepartmentName = dto.DepartmentName;
            department.Alias = dto.Alias;
            department.UpdatedBy = loggedInUserId;
            department.UpdatedOn = DateTimeOffset.Now;
            await _departmentRepository.Update(department);
            await _departmentRepository.SaveChanges();
            return new DepartmentResponse
            {
                Id = dto.Id,
                DepartmentName = dto.DepartmentName,
                Alias = dto.Alias
            };
        }
    }
}
