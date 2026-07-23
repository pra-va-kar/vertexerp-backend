using VertexERP.Domain.Repositories;

namespace VertexERP.Service.LeaveManagement
{
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly ILeaveTypeRepository _leaveTypeRepository;

        public LeaveTypeService(ILeaveTypeRepository leaveTypeRepository)
        {
            _leaveTypeRepository = leaveTypeRepository;
        }

        public async Task<List<LeaveTypeDTO>> GetAll()
        {
            var leaveTypes = (await _leaveTypeRepository.FindAll()).ToList();
            var result = leaveTypes.Select(f => new LeaveTypeDTO
            {
                Id = f.Id,
                Name = f.Name,
            }).ToList();
            return result;
        } 
    }
}
