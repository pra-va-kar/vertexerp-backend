using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Service.RealTimeCommunication;
using VertexERP.Service.Vacancy;

namespace VertexERP.Service.Interview
{
    public class InterviewService : IInterviewService
    {
        private readonly IInterviewEvaluationRepository _interviewEvaluationRepository;
        private readonly IInterviewEvaluationDetailsRepository _interviewEvaluationDetailsRepository;
        private readonly IVacancyRepository _vacancyRepository;
        private readonly IVacancyReferralRepository _vacancyReferralRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationRepository _notificationRepository;
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly VertexERPDbContext _vertexERPDbContext;

        public InterviewService(IInterviewEvaluationRepository interviewEvaluationRepository,
            IInterviewEvaluationDetailsRepository interviewEvaluationDetailsRepository,
            IVacancyRepository vacancyRepository,
            IVacancyReferralRepository vacancyReferralRepository,
            IEmployeeRepository employeeRepository,
            UserManager<ApplicationUser> userManager,
            INotificationRepository notificationRepository,
            IHubContext<RealTimeCommunicationHub> hubContext,
            VertexERPDbContext vertexERPDbContext)
        {
            _interviewEvaluationRepository = interviewEvaluationRepository;
            _interviewEvaluationDetailsRepository = interviewEvaluationDetailsRepository;
            _vacancyRepository = vacancyRepository;
            _vacancyReferralRepository = vacancyReferralRepository;
            _employeeRepository = employeeRepository;
            _userManager = userManager;
            _notificationRepository = notificationRepository;
            _hubContext = hubContext;
            _vertexERPDbContext = vertexERPDbContext;
        }

        public async Task<string> AssignInterviewer(int vacancyId, int employeeId)
        {
            var vacancyDetail = (await _vacancyRepository.FindByCondition(v => v.Id == vacancyId)).FirstOrDefault() ?? throw new Exception("Vacancy not found.");
            var interviewerDetail = (await _employeeRepository.FindByCondition(e => e.Id == employeeId)).Include(e => e.User).Where(e => e.User.IsActive).FirstOrDefault() ?? throw new Exception("Interviewer not found.");
            vacancyDetail.InterviewerId = employeeId;
            await _vacancyRepository.Update(vacancyDetail);
            await _vacancyRepository.SaveChanges();
            await _hubContext.Clients.User(interviewerDetail.UserId)
                                           .SendAsync("ReceiveNotification", "You have been assigned as an interviewer.");
            var interviewerNotification = new Domain.Entities.Notifications()
            {
                Title = "Employee review",
                Message = "Assigned as an interviewer.",
                UserId = interviewerDetail.UserId,
                NotificationType = Domain.Enum.NotificationType.Alert,
                Source = Domain.Enum.NotificationSource.Interview,
                SourceId = interviewerDetail.Id.ToString(),  // Link notification to specific vacancy
                RedirectionUrl = $"api/vacancy/{vacancyDetail.Id}",
                CreatedBy = vacancyDetail.CreatedBy,
                CreatedOn = DateTimeOffset.Now,
            };
            await _notificationRepository.Create(interviewerNotification);
            await _notificationRepository.SaveChanges();
            return ($"{interviewerDetail.User.FullName} has been successfully assigned as the interviewer for vacancy of {vacancyDetail.JobTitle}.");
        }
        public async Task<string> CreateOrEdit(InterviewDTO interviewDTO, string loggedInUserId)
        {
            var loggedInUser = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).FirstOrDefault() ?? throw new Exception("Invalid user.");
            var intervieweeDetail = (await _vacancyReferralRepository.FindByCondition(vr => vr.Id == interviewDTO.IntervieweeId)).FirstOrDefault() ?? throw new Exception("Interviewee not found."); //vacancy referral Details
            var interviewerValidation = (await _vacancyRepository.FindByCondition(v => v.InterviewerId == loggedInUser.Id && v.Id == intervieweeDetail.VacancyId)).FirstOrDefault() ?? throw new Exception("Interviewer not matched for the specific vacancy.");
            var interviewDetail = (await _interviewEvaluationRepository.FindByCondition(ie => ie.Id == interviewDTO.InterviewEvaluationId)).FirstOrDefault();
            var dtoCriteriaIds = interviewDTO.InterviewCriterias
                .Select(c => c.Id)
                .Distinct()
                .ToList();
            if (dtoCriteriaIds.All(id => Enum.IsDefined(typeof(InterviewScoreCriteria), id)))
            {
                using (var transaction = _vertexERPDbContext.Database.BeginTransaction())
                {
                    try
                    {
                        if (interviewDTO.InterviewEvaluationId > 0)
                        {
                            var InterviewEvaluation = (await _interviewEvaluationRepository.FindByCondition(ie => ie.Id == interviewDTO.InterviewEvaluationId)).FirstOrDefault();
                            InterviewEvaluation.Pros = interviewDTO.Pros;
                            InterviewEvaluation.Cons = interviewDTO.Cons;
                            InterviewEvaluation.Remarks = interviewDTO.Remarks;
                            InterviewEvaluation.UpdatedBy = loggedInUserId;
                            InterviewEvaluation.UpdatedOn = DateTimeOffset.Now;
                            await _interviewEvaluationRepository.Update(InterviewEvaluation);
                            await _interviewEvaluationRepository.SaveChanges();
                            var interviewEvaluationDetail = (await _interviewEvaluationDetailsRepository.FindByCondition(i => i.InterviewEvalutaionId == InterviewEvaluation.Id)).ToList();
                            var evaluationDetails = new List<Domain.Entities.InterviewEvaluationDetails>();
                            foreach (var item in interviewEvaluationDetail)
                            {
                                evaluationDetails.Add(new Domain.Entities.InterviewEvaluationDetails
                                {
                                    Id = item.Id,
                                    Score = interviewDTO.InterviewCriterias.Where(ic => ic.Id == item.Criteria)
                                    .Select(ic => ic.Score)
                                    .FirstOrDefault(),
                                    Criteria = item.Criteria,
                                    Remarks = interviewDTO.Remarks,
                                    InterviewEvalutaionId = InterviewEvaluation.Id,
                                    UpdatedBy = loggedInUserId,
                                    UpdatedOn = DateTimeOffset.Now
                                });
                            }
                            _interviewEvaluationDetailsRepository.UpdateRange(evaluationDetails);
                            await _interviewEvaluationDetailsRepository.SaveChanges();
                            transaction.Commit();
                            return ($"Interview Evaluation successfully updated. The Id is {InterviewEvaluation.Id}.");
                        }
                        var InterviewEvaluationDetail = (await _interviewEvaluationRepository.FindByCondition(ie => ie.IntervieweeId == interviewDTO.IntervieweeId)).FirstOrDefault();
                        if (InterviewEvaluationDetail.EqualsAny())
                        {
                            throw new Exception("Interview has already been taken.");
                        }
                        var evalutaion = new Domain.Entities.InterviewEvaluation()
                        {
                            IntervieweeId = interviewDTO.IntervieweeId,
                            InterviewerId = loggedInUser.Id,
                            VacancyId = interviewerValidation.Id,
                            Pros = interviewDTO.Pros,
                            Cons = interviewDTO.Cons,
                            Remarks = interviewDTO.Remarks,
                            Status = interviewDTO.IsAccepted == true ? InterviewStatus.ApprovedForNextRound : InterviewStatus.Denied,
                            CreatedBy = loggedInUserId,
                            CreatedOn = DateTimeOffset.Now
                        };
                        await _interviewEvaluationRepository.Create(evalutaion);
                        await _interviewEvaluationRepository.SaveChanges();
                        var evaluationDetailsList = new List<Domain.Entities.InterviewEvaluationDetails>();
                        foreach (var criteriaId in dtoCriteriaIds)
                        {
                            evaluationDetailsList.Add(new Domain.Entities.InterviewEvaluationDetails
                            {
                                Score = interviewDTO.InterviewCriterias.Where(ic => ic.Id == criteriaId)
                                .Select(ic => ic.Score)
                                .FirstOrDefault(),
                                Criteria = criteriaId,
                                Remarks = interviewDTO.Remarks,
                                InterviewEvalutaionId = evalutaion.Id,
                                CreatedBy = loggedInUserId,
                                CreatedOn = DateTimeOffset.Now
                            });
                        }
                        await _interviewEvaluationDetailsRepository.AddRange(evaluationDetailsList);
                        await _interviewEvaluationDetailsRepository.SaveChanges();
                        await InterviewCompletionNotification(evalutaion);
                        transaction.Commit();
                        return ($"Interview Evaluation successfully added. The Id is {evalutaion.Id}.");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
            }
            else
            {
                return ("Invalid criteria selected. Please select values between 1 and 6.");
            }
        }

        private async Task InterviewCompletionNotification(Domain.Entities.InterviewEvaluation interviewEvaluation)
        {
            var managerDetails = (await _userManager.GetUsersInRoleAsync("Manager")).ToList();
            var managerIds = managerDetails.Select(h => h.Id).ToList();
            if (managerIds.Count() > 0)
            {
                await _hubContext.Clients.Users(managerIds)
                                       .SendAsync("ReceiveNotification", "Interview has been successfully completed");
                var managerList = new List<Domain.Entities.Notifications>();
                foreach (var managerId in managerIds)
                {
                    managerList.Add(new Domain.Entities.Notifications
                    {
                        Title = "Interview Completed.",
                        Message = "Interview has been successfully completed.",
                        UserId = managerId,
                        NotificationType = Domain.Enum.NotificationType.Info,
                        Source = Domain.Enum.NotificationSource.Interview,
                        SourceId = interviewEvaluation.Id.ToString(),
                        RedirectionUrl = $"api/VacancyReferral/{interviewEvaluation.Id}",
                        CreatedBy = interviewEvaluation.CreatedBy,
                    });
                }
                await _notificationRepository.AddRange(managerList);
                await _notificationRepository.SaveChanges();
            }
        }

        public async Task<InterviewEvaluationResponseDTO> GetInterviewEvaluationDetails(int id)
        {
            var interviewEvaluation = (await _interviewEvaluationRepository.FindByCondition(ie => ie.Id == id)).FirstOrDefault() ?? throw new Exception("Interview Details not found.");
            var interviewEvaluationdetails = (await _interviewEvaluationDetailsRepository.FindByCondition(i => i.InterviewEvalutaionId == interviewEvaluation.Id)).ToList();
            var interviewerDetail = (await _employeeRepository.FindByCondition(e => e.Id == interviewEvaluation.InterviewerId)).Include(e => e.User).FirstOrDefault() ?? throw new Exception("Interviewer not found.");
            var intervieweeDetail = (await _vacancyReferralRepository.FindByCondition(vr => vr.Id == interviewEvaluation.IntervieweeId)).FirstOrDefault() ?? throw new Exception("Interviewee not found.");
            var response = new InterviewEvaluationResponseDTO()
            {
                InterviewId = interviewEvaluation.Id,
                IntervieweeId = interviewEvaluation.IntervieweeId,
                IntervieweeName = intervieweeDetail.FullName,
                InterviewerId = interviewerDetail.Id,
                InterviewerName = interviewerDetail.User.FullName,
                InterviewCriterias = interviewEvaluationdetails.Select(ie => new InterviewCriteriaResponseDTO
                {
                    Id = ie.Criteria,
                    Criteria = Enum.GetName(typeof(InterviewScoreCriteria), ie.Criteria),
                    Score = ie.Score,
                    Remarks = ie.Remarks
                }).ToList(),
                Pros = interviewEvaluation.Pros,
                Cons = interviewEvaluation.Cons,
                Remarks = interviewEvaluation.Remarks,
                Status = interviewEvaluation.Status
            };
            return response;
        }

        public async Task<List<InterviewCriteriaCategoryDTO>> GetInterviewCrtieria()
        {
            var criterias = Enum.GetValues(typeof(InterviewScoreCriteria))
                           .Cast<InterviewScoreCriteria>()
                           .Select(s => new InterviewCriteriaCategoryDTO
                           {
                               Id = s,
                               Criteria = s.ToString()
                           })
                           .ToList();
            return criterias;
        }

        public async Task<List<InterviewEvaluationDTO>> GetInterviewedApplicants(int vacancyId)
        {
            return (await _interviewEvaluationRepository.FindByCondition(ie => ie.VacancyId == vacancyId))
                .Include(ie => ie.Vacancy)
                .Include(ie => ie.Interviewee)
                .Include(ie => ie.Employee)
                    .ThenInclude(ie => ie.User)
                .Select(ie => new InterviewEvaluationDTO
                {
                    Id = ie.Id,
                    IntervieweeId = ie.IntervieweeId,
                    IntervieweeName = ie.Interviewee.FullName,
                    InterviewerId = ie.IntervieweeId,
                    InterviewerName = ie.Employee.User.FullName,
                    Pros = ie.Pros,
                    Cons = ie.Cons,
                    Remarks = ie.Remarks,
                    Vacancy = ie.Vacancy.JobTitle,
                    Status = Enum.GetName(typeof(InterviewStatus), ie.Status)
                }).ToList();
        }
    }
}
