using AutoMapper;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.Vehicle
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IMapper _mapper;
        private readonly IVehicleAssignmentRepository _vehicleAssignmentRepository;

        public VehicleService(IVehicleRepository vehicleRepository,
            IMapper mapper,
            IVehicleAssignmentRepository vehicleAssignmentRepository)
        {
            _vehicleRepository = vehicleRepository;
            _mapper = mapper;
            _vehicleAssignmentRepository = vehicleAssignmentRepository;
        }

        public async Task<string> AddOrEdit(VehicleDTO vehicleDTO, string loggedInUserId, List<string> errors)
        {
            var existingVehicleName = (await _vehicleRepository
             .FindByCondition(x => x.Name.ToLower().Trim() == vehicleDTO.Name.ToLower().Trim()))
             .FirstOrDefault();
            if (existingVehicleName != null)
            {
                errors.Add($"Vehicle with name {vehicleDTO.Name}, already exists");
                throw new Exception();
            }
            if (vehicleDTO.Id > 0)
            {
                var vehicleDetail = (await _vehicleRepository.FindByCondition(v => v.Id == vehicleDTO.Id)).FirstOrDefault() ?? throw new Exception("Not found.");
                vehicleDetail.Name = vehicleDTO.Name;
                vehicleDetail.Route = vehicleDTO.Route;
                await _vehicleRepository.Update(vehicleDetail);
                await _vehicleRepository.SaveChanges();
                return ("Successfully Updated.");
            }
            var vehicle = _mapper.Map<Domain.Entities.Vehicle>(vehicleDTO);
            vehicle.CreatedBy = loggedInUserId;
            vehicle.CreatedOn = DateTimeOffset.Now;
            await _vehicleRepository.Create(vehicle);
            await _vehicleRepository.SaveChanges();
            return ("Successfully created.");
        }

        public async Task<string> Delete(int Id)
        {
            var vehicle = (await _vehicleRepository.FindByCondition(v => v.Id == Id)).FirstOrDefault() ?? throw new Exception("Not Found.");
            var vehicleAssignmentDetails = (await _vehicleAssignmentRepository.FindByCondition(va => va.VehicleId == Id)).FirstOrDefault();
            if(vehicleAssignmentDetails != null)
            {
               throw new Exception ("Cannot be deleted. It has already been assigned to the employees.");
            }
            await _vehicleRepository.Delete(vehicle);
            await _vehicleRepository.SaveChanges();
            return ("Successfully deleted.");
        }

        public async Task<List<VehicleDTO>> GetAll()
        {
            var vehicles = (await _vehicleRepository.FindAll()).ToList();
            var result = _mapper.Map<List<VehicleDTO>>(vehicles);
            return result;
        }
    }
}
