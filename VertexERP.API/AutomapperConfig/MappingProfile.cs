using AutoMapper;
using VertexERP.API.Project;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;
using VertexERP.Service.Asset;
using VertexERP.Service.AssetRequest;
using VertexERP.Service.AssetReturn;
using VertexERP.Service.Category;
using VertexERP.Service.Department;
using VertexERP.Service.EmployeeLeaveRequest;
using VertexERP.Service.EmployeeService;
using VertexERP.Service.FiscalYear;
using VertexERP.Service.HolidayAllocations;
using VertexERP.Service.LunchOrdersService;
using VertexERP.Service.OfficeEvents;
using VertexERP.Service.PhysicalVerfication;
using VertexERP.Service.Project;
using VertexERP.Service.RevokedToken;
using VertexERP.Service.User;
using VertexERP.Service.Vehicle;
using VertexERP.Service.VehicleAssignment;
using VertexERP.Service.Vender;
using VertexERP.Service.VenderProposal;

namespace VertexERP.API.AutomapperConfig
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<AssetDto, Domain.Entities.Asset>();
            CreateMap<AssetRequestCreateDto, Domain.Entities.Asset>();
            
            CreateMap<Domain.Entities.Asset, AssetDto>();
            CreateMap<Domain.Entities.Asset, AssetDetailDto>();


            CreateMap<AssetRequestDto, Domain.Entities.AssetRequest>();

            CreateMap<Domain.Entities.AssetRequest, AssetRequestDto>();

            CreateMap<Domain.Entities.AssetRequest, AssetResponseDto>();

            CreateMap<Domain.Entities.ApplicationUser, UserDto>();

            CreateMap<Domain.Entities.AssetPhysicalVerification, PhysicalVerificationResponse>();

            CreateMap<Domain.Entities.Vender, VenderDto>().ReverseMap();
            CreateMap<Domain.Entities.Vender, VenderResponseDto>().ReverseMap();

            CreateMap<Domain.Entities.VendorProposal, VendorProposalResponseDto>().ReverseMap();
            CreateMap<Domain.Entities.Category, CategoryDto>().ReverseMap();

            CreateMap<FilterAssetResponseDto, InventoryAssignmentReportResponseDto>().ForMember(dest => dest.AssignedQuantity, opt => opt.MapFrom(src => src.Quantity)).ReverseMap();

            CreateMap<RegisterEmployeeDto, Employee>().ReverseMap();

            CreateMap<EmployeeAddressDto, EmployeeAddress>().ReverseMap();
            CreateMap<Employee, EmployeeDetailedDto>().ReverseMap();
            CreateMap<Department, DepartmentDTO>().ReverseMap();
            CreateMap<EmployeeAddress, EmployeeAddressDto>().ReverseMap();
            CreateMap<EmployeeFiles, EmployeeFilesDto>().ReverseMap();
            CreateMap<Domain.Entities.FiscalYear, FiscalYearDTO>().ReverseMap();
            CreateMap<EmployeeLeaveRequestDto, EmployeeLeave>().ReverseMap();
            CreateMap<EmployeeLeave, EmployeeLeaveResponseDto>().ReverseMap();
            CreateMap<EmployeeLeaveLog, EmployeeLeaveResponseLogDto>().ReverseMap();
            CreateMap<Domain.Entities.LunchOrder, LunchOrderDto>().ReverseMap();
            CreateMap<HolidayAllocation,HolidayAllocationDto>().ReverseMap();
            CreateMap<RevokedTokenDto, Domain.Entities.RevokedToken>().ReverseMap();
            CreateMap<VehicleDTO, Domain.Entities.Vehicle>().ReverseMap();
            CreateMap<VehicleAssignmentDTO, Domain.Entities.VehicleAssignment>().ReverseMap();
            CreateMap<EmployeeLeaveDatesResponseDto, EmployeeLeaveDates>().ReverseMap();
            CreateMap<Domain.Entities.AssetReturn, AssetReturnDetailResponseDto>().ReverseMap();
            CreateMap<Domain.Entities.AssetReturn, AssetReturnRequestDto>().ReverseMap();
            CreateMap<Domain.Entities.LunchOrder, SingleDayLunchOrderDTO>().ReverseMap();
            CreateMap<ProjectModel,ProjectServiceDto>().ReverseMap();
            CreateMap<BulkAddEmployeeDto, Employee>().ReverseMap();
            CreateMap<Domain.Entities.OfficeEvent, OfficeEventDto>().ReverseMap();
        }
    }
}
