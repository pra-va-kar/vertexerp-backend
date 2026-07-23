using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Service.RealTimeCommunication;

namespace VertexERP.Service.FiscalYear
{
    public class FiscalYearService : IFiscalYearService
    {
        private readonly IFiscalYearRepository _fiscalYearRepository;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly INotificationRepository _notificationRepository;

        public FiscalYearService(IFiscalYearRepository fiscalYearRepository, IMapper mapper, UserManager<ApplicationUser> userManager,
            IHubContext<RealTimeCommunicationHub> hubContext,
            INotificationRepository notificationRepository)
        {
            _fiscalYearRepository = fiscalYearRepository;
            _mapper = mapper;
            _userManager = userManager;
            _hubContext = hubContext;
            _notificationRepository = notificationRepository;
        }

        public async Task<List<FiscalYearDTO>> GetAll()
        {
            var result = await _fiscalYearRepository.FindAll();
            return _mapper.Map<List<FiscalYearDTO>>(result);
        }

        public async Task<string> Edit(EditfiscalYearDTO fiscalYearDTO, string loggedInUser, List<string> errors)
        {
            var fiscalYear = (await _fiscalYearRepository.FindByCondition(f => f.Id == fiscalYearDTO.Id)).FirstOrDefault();
            if(fiscalYear == null)
            {
                errors.Add("Fiscal Year not found.");
                return String.Join(", ", errors);
            }
            fiscalYear.Name = fiscalYearDTO.Name;
            await _fiscalYearRepository.Update(fiscalYear);
            await _fiscalYearRepository.SaveChanges();
            return ("FiscalYear has been updated.");
        }


        public async Task SetFiscalYear()
        {
            DateOnly dateOnly = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            var fiscalYear = (await _fiscalYearRepository.FindByCondition(f => f.IsCurrent)).FirstOrDefault();
            if (fiscalYear == null)
            {
                var currentFiscalYear = (await _fiscalYearRepository.FindByCondition(f => dateOnly >= f.StartDate && dateOnly <= f.EndDate)).FirstOrDefault();
                currentFiscalYear.IsCurrent = true;
                currentFiscalYear.UpdatedOn = DateTimeOffset.Now;
                await _fiscalYearRepository.Update(currentFiscalYear);
                await _fiscalYearRepository.SaveChanges();
                await ChangedFiscalYearNotification($"Fiscal Year {currentFiscalYear.Name} has started.", currentFiscalYear);
                return;
            }
            else
            {
                var fiscalYears = (await _fiscalYearRepository.FindAll()).ToList();
                var currentFiscalYear = fiscalYears.Where(fy => dateOnly >= fy.StartDate && dateOnly <= fy.EndDate).FirstOrDefault();
                if (fiscalYear.Id == currentFiscalYear.Id)
                {
                    return;
                }
                else
                {
                    fiscalYear.IsCurrent = false;
                    fiscalYear.UpdatedOn = DateTimeOffset.Now;
                    await _fiscalYearRepository.Update(fiscalYear);
                    await _fiscalYearRepository.SaveChanges();
                    currentFiscalYear.IsCurrent = true;
                    currentFiscalYear.UpdatedOn = DateTimeOffset.Now;
                    await _fiscalYearRepository.Update(currentFiscalYear);
                    await _fiscalYearRepository.SaveChanges();
                    await ChangedFiscalYearNotification($"Fiscal Year {currentFiscalYear.Name} has started.", currentFiscalYear);
                    return;
                }
            }
        }
        private async Task ChangedFiscalYearNotification(string message, Domain.Entities.FiscalYear fiscalYear)
        {
            var hrIds = (await _userManager.GetUsersInRoleAsync("HR")).Select(x => x.Id).ToList();
            if (hrIds.Count > 0)
            {
                await _hubContext.Clients.Users(hrIds)
                                       .SendAsync("ReceiveNotification", message);
                var hrList = new List<Domain.Entities.Notifications>();
                foreach (var hrId in hrIds)
                {
                    hrList.Add(new Domain.Entities.Notifications
                    {
                        Title = "New fiscal Year",
                        Message = message,
                        UserId = hrId,
                        NotificationType = Domain.Enum.NotificationType.Alert,
                        Source = Domain.Enum.NotificationSource.FiscalYearAnnoucement,
                        SourceId = fiscalYear.Id.ToString(),  // Link notification to specific vacancy
                        RedirectionUrl = $"api/FiscalYear/{fiscalYear.Id}",
                        CreatedBy = fiscalYear.CreatedBy
                    });
                }
                await _notificationRepository.AddRange(hrList);
                await _notificationRepository.SaveChanges();
            }
        }
    }
}
