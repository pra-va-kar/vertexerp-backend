using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.VehicleAssignment
{
    public class VehicleAssignmentService : IVehicleAssignmentService
    {
        private readonly IVehicleAssignmentRepository _vehicleAssignmentRepository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IMapper _mapper;
        private readonly IEmployeeRepository _employeeRepository;

        public VehicleAssignmentService(IVehicleAssignmentRepository vehicleAssignmentRepository,
            IVehicleRepository vehicleRepository,
            IMapper mapper,
            IEmployeeRepository employeeRepository)
        {
            _vehicleAssignmentRepository = vehicleAssignmentRepository;
            _vehicleRepository = vehicleRepository;
            _mapper = mapper;
            _employeeRepository = employeeRepository;
        }

        public async Task<VehicleAssignmentResponse> AddOrEdit(VehicleAssignmentDTO dto, string loggedInUserId)
        {
            var employeeDetails = (await _employeeRepository.FindByCondition(e => e.Id == dto.EmployeeId))
                .Include(e=> e.User)
                
                .FirstOrDefault() ?? throw new Exception("Employee not found.");
            var vehicleDetails = (await _vehicleRepository.FindByCondition(v => v.Id == dto.VehicleId)).FirstOrDefault() ?? throw new Exception("Vehicle not found.");
            var vehicleAssigned = (await _vehicleAssignmentRepository.FindByCondition(va => va.EmployeeId == dto.EmployeeId)).FirstOrDefault();
            if (vehicleAssigned == null)
            {
                var vehicleAssignment = _mapper.Map<Domain.Entities.VehicleAssignment>(dto);
                vehicleAssignment.CreatedBy = loggedInUserId;
                vehicleAssignment.CreatedOn = DateTimeOffset.Now;
                await _vehicleAssignmentRepository.Create(vehicleAssignment);
                await _vehicleAssignmentRepository.SaveChanges();
                return new VehicleAssignmentResponse()
                {
                    EmployeeId = employeeDetails.Id,
                    EmployeeName = employeeDetails.User.FullName,
                    ShiftEndTime = employeeDetails.Workshift?.StartTime ?? null,
                    ShiftStartTime = employeeDetails.Workshift?.EndTime ?? null,
                    VehicleId = vehicleDetails.Id,
                    VehicleName = vehicleDetails.Name
                };
            }
            vehicleAssigned.VehicleId = dto.VehicleId;
            vehicleAssigned.UpdatedBy = loggedInUserId;
            vehicleAssigned.UpdatedOn = DateTimeOffset.Now;
            await _vehicleAssignmentRepository.Update(vehicleAssigned);
            await _vehicleAssignmentRepository.SaveChanges();
            return new VehicleAssignmentResponse()
            {
                EmployeeId = employeeDetails.Id,
                EmployeeName = employeeDetails.User.FullName,
                ShiftEndTime = employeeDetails.Workshift?.StartTime ?? null,
                ShiftStartTime = employeeDetails.Workshift?.EndTime ?? null,
                VehicleId = vehicleDetails.Id,
                VehicleName = vehicleDetails.Name
            };
        }

        public async Task<string> Delete(int EmployeeId)
        {
            var vehicleAssignment = (await _vehicleAssignmentRepository.FindByCondition(va => va.EmployeeId == EmployeeId)).FirstOrDefault() ?? throw new Exception("Not Found.");
            await _vehicleAssignmentRepository.Delete(vehicleAssignment);
            await _vehicleAssignmentRepository.SaveChanges();
            return ("Successfully Deleted.");
        }

        public async Task<List<VehicleAssignmentResponse>> GetAll(int? vehicleId)
        {
            return (await _vehicleAssignmentRepository.FindByCondition(va => vehicleId == null || va.VehicleId == vehicleId))
                .Include(va => va.Employee).ThenInclude(va => va.User)
                .Include(va => va.Employee).ThenInclude(va => va.Workshift)
                .Include(va => va.Vehicle)
                   .Select(va => new VehicleAssignmentResponse
                   {
                       EmployeeId = va.EmployeeId,
                       EmployeeName = va.Employee.User.FullName,
                       VehicleId = va.VehicleId,
                       VehicleName = va.Vehicle.Name,
                       ShiftStartTime = va.Employee.Workshift?.StartTime ?? null,
                       ShiftEndTime = va.Employee.Workshift?.EndTime ?? null,
                   }).ToList();
        }

        public async Task<List<EmployeeWithUnassignedVeicleDTO>> GetEmployeeWithVehicleUnassigned()
        {
            var employeeDetails = (await _employeeRepository.FindByCondition(e => e.PickUpLocation != null)).Include(e => e.User).Where(e => e.User.IsActive)
                .Include(e => e.Workshift).ToList();
            var employeeIds = employeeDetails.Select(e => e.Id).ToList();
            var assignedEmployeeIds = (await _vehicleAssignmentRepository
                .FindByCondition(va => employeeIds.Contains(va.EmployeeId)))
                .Select(va => va.EmployeeId)
                .ToList();
            var unassignedEmployees = employeeDetails
                .Where(e => !assignedEmployeeIds.Contains(e.Id))
                .Select(e => new EmployeeWithUnassignedVeicleDTO
                {
                    EmployeeId = e.Id,
                    EmployeeName = e.User.FullName,
                    PickUpLocation = e.PickUpLocation,
                    ShiftStartTime = e.Workshift?.StartTime ?? null,
                    ShiftEndTime = e.Workshift?.EndTime ?? null
                })
                .ToList();

            return unassignedEmployees;
        }
    }
}
