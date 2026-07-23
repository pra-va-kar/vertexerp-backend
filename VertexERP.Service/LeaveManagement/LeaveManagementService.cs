using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Service.LeaveManagement
{
    public class LeaveManagementService : ILeaveManagementService
    {
        private readonly ILeaveManagementRepository _leaveManagementRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IFiscalYearRepository _fiscalYearRepository;

        public LeaveManagementService(ILeaveManagementRepository leaveManagementRepository, ILeaveTypeRepository leaveTypeRepository, IFiscalYearRepository fiscalYearRepository)
        {
            _leaveManagementRepository = leaveManagementRepository;
            _leaveTypeRepository = leaveTypeRepository;
            _fiscalYearRepository = fiscalYearRepository;
        }

        public async Task<List<LeaveResponse>> GetAll()
        { 
            var query = from leave in await _leaveManagementRepository.FindAll()
                         join fiscalYear in await _fiscalYearRepository.FindAll()
                         on leave.FiscalYearId equals fiscalYear.Id
                         join leaveType in await _leaveTypeRepository.FindAll()
                         on leave.LeaveTypeId equals leaveType.Id
                         select new
                         {
                             leave.FiscalYearId,
                             FiscalYearName = fiscalYear.Name,
                             LeaveTypeId = leaveType.Id,
                             LeaveTypeName = leaveType.Name,
                             leave.DaysAllocated
                         };
            var result = query
                .GroupBy(x => new { x.FiscalYearId, x.FiscalYearName })
                .Select(g => new LeaveResponse
                {
                    Id = g.Key.FiscalYearId,
                    FiscalYearName = g.Key.FiscalYearName,
                    LeaveTypes = g.Select(l => new Response
                    {
                        Id = l.LeaveTypeId,
                        LeaveTypeName = l.LeaveTypeName,
                        DaysAllocated = l.DaysAllocated
                    }).ToList()
                })
                .ToList();
            return new List<LeaveResponse>(result);
        }

        public async Task<LeaveResponse> GetById(int fiscalYearId)
        {
            var leaveConfigurations = await _leaveManagementRepository.FindAll();

            var query = (from leave in leaveConfigurations
                         join fiscalYear in await _fiscalYearRepository.FindByCondition(f => f.Id == fiscalYearId)
                         on leave.FiscalYearId equals fiscalYear.Id
                         join leaveType in await _leaveTypeRepository.FindAll()
                         on leave.LeaveTypeId equals leaveType.Id
                         select new
                         {
                             leave.FiscalYearId,
                             FiscalYearName = fiscalYear.Name,
                             LeaveTypeId = leaveType.Id,
                             LeaveTypeName = leaveType.Name,
                             leave.DaysAllocated
                         }).ToList();
            if (!query.Any())
            {
                return null;
            }
            var groupedResult = query
                .GroupBy(x => new { x.FiscalYearId, x.FiscalYearName })
                .Select(g => new LeaveResponse
                {
                    Id = g.Key.FiscalYearId,
                    FiscalYearName = g.Key.FiscalYearName,
                    LeaveTypes = g.Select(l => new Response
                    {
                        Id = l.LeaveTypeId,
                        LeaveTypeName = l.LeaveTypeName,
                        DaysAllocated = l.DaysAllocated
                    }).ToList()
                })
                .FirstOrDefault();

            return new LeaveResponse
            {
                Id = fiscalYearId, 
                FiscalYearName = groupedResult.FiscalYearName,
                LeaveTypes = groupedResult.LeaveTypes
            };
        }

        public async Task<string> CreateOrEdit(CreateLeaveAllocationDTO request, string loggedInUser, List<string> errors)
        {
            var leaveTypes = (await _leaveTypeRepository.FindAll()).ToList();
            var leaveTypeIds = leaveTypes.Select(l => l.Id).ToList();
            var requestLeaveTypeIds = request.LeaveAllocations.Select(p => p.LeaveTypeId).ToList();
            var duplicates = requestLeaveTypeIds.GroupBy(id => id)
                                     .Where(g => g.Count() > 1)
                                     .Select(g => g.Key)
                                     .ToList();


            if (duplicates.Any())
            {
                errors.Add($"The following LeaveTypeIds are duplicated: {string.Join(", ", duplicates)}");
            }
            if (errors.Count > 0)
            {
                return String.Join(", ", errors);
            }
            bool areEqual = leaveTypeIds.SequenceEqual(requestLeaveTypeIds);

            if (areEqual == true)
            {
                var fiscalYear = (await _fiscalYearRepository.FindByCondition(f => f.Id == request.FiscalYearId)).FirstOrDefault();
                if (fiscalYear == null)
                {
                    errors.Add("Fiscal Year not found.");
                }
                var leaveConfiguration = (await _leaveManagementRepository.FindByCondition(x => x.FiscalYearId == request.FiscalYearId)).ToList();
                var configurationleaveTypeIds = leaveConfiguration.Select(x => x.LeaveTypeId).ToList();
                bool isEqual = leaveTypeIds.SequenceEqual(configurationleaveTypeIds);
                if (isEqual == true)
                {
                    errors.Add($"Leave allocation is already done for the fiscal year {fiscalYear.Name}");
                }
                else
                {
                    var leaveTypeIdsToAdd = requestLeaveTypeIds.Except(configurationleaveTypeIds).ToList();
                    var leaveConfigurations = new List<LeaveConfiguration>();
                    foreach (var leaveTypeId in leaveTypeIdsToAdd)
                    {
                        var leaveAllocation = request.LeaveAllocations.FirstOrDefault(x => x.LeaveTypeId == leaveTypeId);
                        if (leaveAllocation != null)
                        {
                            leaveConfigurations.Add(new LeaveConfiguration
                            {
                                FiscalYearId = request.FiscalYearId,
                                LeaveTypeId = leaveAllocation.LeaveTypeId,
                                DaysAllocated = leaveAllocation.DaysAllocated,
                                CreatedBy = loggedInUser,
                                CreatedOn = DateTimeOffset.Now
                            });
                        }
                    }
                    await _leaveManagementRepository.AddRange(leaveConfigurations);
                    await _leaveManagementRepository.SaveChanges();
                }
                if (errors.Count > 0)
                {
                    return String.Join(", ", errors);
                }

                return ("Leave allocations created successfully.");
            }
            else
            {
                if (requestLeaveTypeIds.Count() > leaveTypeIds.Count())
                {
                    var leaveTypeIdsExcessive = requestLeaveTypeIds.Except(leaveTypeIds).ToList();
                    return ($"These leaveType {string.Join(',', leaveTypeIdsExcessive)} excessive.");
                }
                else
                {
                    var leaveTypeIdsMissing = leaveTypeIds.Except(requestLeaveTypeIds).ToList();
                    return ($"These leaveType {string.Join(',', leaveTypeIdsMissing)} missing.");

                }
            }

        }
    }
}
