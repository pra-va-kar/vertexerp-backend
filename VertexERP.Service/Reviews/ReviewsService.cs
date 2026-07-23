using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MimeKit;
using VertexERP.Common.Attributes;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.EmailService;
using VertexERP.Service.RealTimeCommunication;

namespace VertexERP.Service.Reviews
{
    public class ReviewsService : IReviewsService
    {
        private readonly IReviewsRepository _reviewsReposirtory;
        private readonly ICompetencyRepository _competencyReposirtory;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ISupervisorRepository _supervisorRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationRepository _notificationRepository;
        private readonly IHubContext<RealTimeCommunicationHub> _hubContext;
        private readonly IPerformanceEvaluationRepository _performanceEvaluationRepository;
        private readonly ICompetencyRemarksRepository _competencyRemarksRepository;
        private readonly IReviewQuestionsRepository _reviewQuestionsRepository;
        private readonly IReviewAnswersRepository _reviewAnswersRepository;
        private readonly VertexERPDbContext _vertexERPDbContext;
        private readonly IConfiguration _configuration;
        private readonly IEmailSender _emailSender;
        private readonly EmailConfiguration _emailConfig;
        private readonly IFormRepository _formRepository;
        private readonly IReviewLogRepository _reviewLogRepository;
        private readonly ICriteriaRepository _criteriaReposirtory;

        public ReviewsService(IReviewsRepository reviewsReposirtory,
            ICriteriaRepository criteriaReposirtory,
            ICompetencyRepository competencyReposirtory,
            IEmployeeRepository employeeRepository,
            ISupervisorRepository supervisorRepository,
            UserManager<ApplicationUser> userManager,
            INotificationRepository notificationRepository,
            IHubContext<RealTimeCommunicationHub> hubContext,
            IPerformanceEvaluationRepository performanceEvaluationRepository,
            ICompetencyRemarksRepository competencyRemarksRepository,
            IReviewQuestionsRepository reviewQuestionsRepository,
            IReviewAnswersRepository reviewAnswersRepository,
            VertexERPDbContext vertexERPDbContext,
            IConfiguration configuration,
            IEmailSender emailSender,
            EmailConfiguration emailConfig,
            IFormRepository formRepository,
            IReviewLogRepository reviewLogRepository)
        {
            _reviewsReposirtory = reviewsReposirtory;
            _criteriaReposirtory = criteriaReposirtory;
            _competencyReposirtory = competencyReposirtory;
            _employeeRepository = employeeRepository;
            _supervisorRepository = supervisorRepository;
            _userManager = userManager;
            _notificationRepository = notificationRepository;
            _hubContext = hubContext;
            _performanceEvaluationRepository = performanceEvaluationRepository;
            _competencyRemarksRepository = competencyRemarksRepository;
            _reviewQuestionsRepository = reviewQuestionsRepository;
            _reviewAnswersRepository = reviewAnswersRepository;
            _vertexERPDbContext = vertexERPDbContext;
            _configuration = configuration;
            _emailSender = emailSender;
            _emailConfig = emailConfig;
            _formRepository = formRepository;
            _reviewLogRepository = reviewLogRepository;
        }

        public async Task<ReviewHistoryDTO> GetReviews(int id, bool isReviewed)
        {
            var reviewDetails = (await _reviewsReposirtory.FindByCondition(p => p.EmployeeId == id)).AsNoTracking().ToList();
            var employeeDetail = (await _employeeRepository.FindByCondition(e => e.Id == id)).Include(e => e.User).FirstOrDefault() ?? throw new BadRequestException("Employee not found.");
            var reviewIds = reviewDetails.Select(r => r.Id).ToList();
            var reviewLogDetails = (await _reviewLogRepository.FindByCondition(rl => reviewIds.Contains(rl.ReviewId))).Include(rl => rl.Review).OrderByDescending(rl => rl.CreatedOn).ToList();
            if (isReviewed)
            {
                reviewDetails = reviewDetails.Where(r => r.Status == ReviewStatus.Reviewed).ToList();

                var sortedReviews = reviewDetails.OrderBy(r => r.CreatedOn).ToList();
                var reviewHistoryList = new List<ReviewDetailsDTO>();

                for (int i = 0; i < sortedReviews.Count; i++)
                {
                    var review = sortedReviews[i];
                    var formDetail = (await _formRepository.FindByCondition(f => f.Id == review.FormId)).FirstOrDefault();
                    var (reviewStartDate, reviewEndDate) = GetReviewDateRange(i, sortedReviews, employeeDetail.DateOfJoining);

                    reviewHistoryList.Add(new ReviewDetailsDTO
                    {
                        ReviewId = review.Id,
                        FormId = review.FormId ?? null,
                        FormName = formDetail?.Name ?? null,
                        ReviewStartDate = reviewStartDate,
                        ReviewEndDate = reviewEndDate,
                        SubmittedOn = reviewLogDetails
                            .Where(rl => rl.ReviewId == review.Id && rl.ReviewStatus == ReviewStatus.FormSentToSupervisor)
                            .Select(rl => (DateOnly?)DateOnly.FromDateTime(rl.CreatedOn.Value.DateTime))
                            .FirstOrDefault(),
                        Status = Enum.GetName(typeof(ReviewStatus), review.Status),
                        FinalRating = review.TotalScore / 2,
                        CompletedDate = reviewLogDetails
                            .Where(rl => rl.ReviewId == review.Id && rl.ReviewStatus == ReviewStatus.Reviewed)
                            .Select(rl => (DateOnly?)DateOnly.FromDateTime(rl.CreatedOn.Value.DateTime))
                            .FirstOrDefault(),
                        LastUpdated = null,
                        Deadline = null,
                        ReviewDate = DateOnly.FromDateTime(review.CreatedOn.Value.Date),
                        ReceivedOn = null
                    });
                }

                var result = new ReviewHistoryDTO
                {
                    EmployeeId = id,
                    EmployeeName = employeeDetail.User.FullName,
                    JoinedDate = employeeDetail.DateOfJoining.HasValue ? employeeDetail.DateOfJoining : null,
                    ReviewHistory = reviewHistoryList,
                    OnGoingReview = null
                };
                return result;
            }
            else
            {
                reviewDetails = reviewDetails.Where(r => r.Status != ReviewStatus.Reviewed && r.Status != ReviewStatus.Pending).ToList();
                var sortedReviews = reviewDetails.OrderBy(r => r.CreatedOn).ToList();
                var OnGoingReviewList = new List<ReviewDetailsDTO>();
                for (int i = 0; i < sortedReviews.Count; i++)
                {
                    var review = sortedReviews[i];
                    var formDetail = (await _formRepository.FindByCondition(f => f.Id == review.FormId)).FirstOrDefault();
                    var (reviewStartDate, reviewEndDate) = GetReviewDateRange(i, sortedReviews, employeeDetail.DateOfJoining);
                    OnGoingReviewList.Add(new ReviewDetailsDTO
                    {
                        ReviewId = review.Id,
                        FormId = review.FormId ?? null,
                        FormName = formDetail?.Name ?? null,
                        ReviewStartDate = reviewStartDate,
                        ReviewEndDate = reviewEndDate,
                        SubmittedOn = reviewLogDetails.Where(rl => rl.ReviewId == review.Id && rl.ReviewStatus == ReviewStatus.FormSentToSupervisor)
                                        .Select(rl => (DateOnly?)DateOnly.FromDateTime(rl.CreatedOn.Value.DateTime)).FirstOrDefault(),
                        Status = review.Status == ReviewStatus.FormSentToEmployee && review.FormSaveStatus == FormSaveStatus.Draft ?
                                        "In Progress" : review.FormSaveStatus == null ?
                                                        "Pending Action" : Enum.GetName(typeof(ReviewStatus), review.Status),
                        FinalRating = null,
                        CompletedDate = null,
                        LastUpdated = reviewLogDetails.Where(rl => rl.ReviewId == review.Id && rl.ReviewStatus == ReviewStatus.FormSentToEmployee && rl.FormSaveStatus == FormSaveStatus.Draft)
                                       .Select(rl => (DateOnly?)DateOnly.FromDateTime(rl.CreatedOn.Value.DateTime)).FirstOrDefault(),
                        Deadline = reviewLogDetails.Where(rl => rl.ReviewId == review.Id && rl.ReviewStatus == ReviewStatus.FormSentToEmployee)
                                    .Select(rl => (DateOnly?)DateOnly.FromDateTime(rl.CreatedOn.Value.DateTime).AddDays(15)).FirstOrDefault(),
                        ReviewDate = DateOnly.FromDateTime(review.CreatedOn.Value.Date),
                        ReceivedOn = null,
                        ReviewStatus = review.Status
                    });
                }
                var filteredOngoingReview = OnGoingReviewList
                    .Where(x => x.ReviewStatus != ReviewStatus.Reviewed && x.ReviewStatus != ReviewStatus.Pending).ToList();

                var result = new ReviewHistoryDTO
                {
                    EmployeeId = id,
                    EmployeeName = employeeDetail.User.FullName,
                    JoinedDate = employeeDetail.DateOfJoining,
                    ReviewHistory = null,
                    OnGoingReview = filteredOngoingReview
                };


                return result;
            }
        }
        public async Task<List<TeamReviewHistoryDTO>> GetTeamReviews(bool isReviewed, string loggedInUserId)
        {
            var supervisorDetail = (await _employeeRepository.FindByCondition(p => p.UserId == loggedInUserId)).FirstOrDefault() ?? throw new BadRequestException("Supervisor not found.");
            var reviewDetails = (await _reviewsReposirtory.FindByCondition(r => r.SupervisorId == supervisorDetail.Id))
                                .Include(r => r.Employee)
                                    .ThenInclude(r => r.User)
                                .AsNoTracking().ToList();
            var reviewIds = reviewDetails.Select(r => r.Id).ToList();
            var reviewLogDetails = (await _reviewLogRepository.FindByCondition(rl => reviewIds.Contains(rl.ReviewId))).Include(rl => rl.Review).ToList();

            var groupedReviews = reviewDetails
                .GroupBy(r => r.EmployeeId)
                .ToDictionary(g => g.Key, g => g.OrderBy(r => r.CreatedOn).ToList());

            if (isReviewed)
            {
                reviewDetails = reviewDetails.Where(r => r.Status == ReviewStatus.Reviewed).ToList();
                var historyList = new List<TeamReviewHistoryDTO>();
                foreach (var review in reviewDetails)
                {
                    if (!groupedReviews.TryGetValue(review.EmployeeId, out var sortedReviews))
                        continue;

                    var index = sortedReviews.FindIndex(r => r.Id == review.Id);
                    if (index == -1)
                        continue;

                    var (reviewStartDate, reviewEndDate) = GetReviewDateRange(index, sortedReviews, review.Employee.DateOfJoining);
                    var formDetail = (await _formRepository.FindByCondition(f => f.Id == review.FormId)).FirstOrDefault();
                    var submittedOn = reviewLogDetails
                        .Where(rl => rl.ReviewId == review.Id &&
                                     rl.ReviewStatus == ReviewStatus.FormSentToSupervisor &&
                                     rl.FormSaveStatus == FormSaveStatus.Save)
                        .Select(rl => DateOnly.FromDateTime(rl.CreatedOn.Value.DateTime))
                        .FirstOrDefault();

                    var completedDate = reviewLogDetails
                        .Where(rl => rl.ReviewId == review.Id &&
                                     rl.ReviewStatus == ReviewStatus.Reviewed)
                        .Select(rl => DateOnly.FromDateTime(rl.CreatedOn.Value.DateTime))
                        .FirstOrDefault();

                    historyList.Add(new TeamReviewHistoryDTO
                    {
                        EmployeeId = review.EmployeeId,
                        EmployeeName = review.Employee.User.FullName,
                        JoinedDate = review.Employee.DateOfJoining,
                        ReviewHistory = null,
                        ReviewId = review.Id,
                        ReviewDate = DateOnly.FromDateTime(review.CreatedOn.Value.Date),
                        ReviewStartDate = reviewStartDate,
                        ReviewEndDate = reviewEndDate,
                        SubmittedOn = submittedOn,
                        Status = Enum.GetName(typeof(ReviewStatus), review.Status),
                        FinalRating = (review.TotalScore) / 2,
                        CompletedDate = completedDate,
                        LastUpdated = null,
                        Deadline = null,
                        ReceivedOn = null,
                        FormId = formDetail?.Id,
                        FormName = formDetail?.Name,
                    });
                }

                return historyList;
            }
            else
            {
                reviewDetails = reviewDetails.Where(r => r.Status != ReviewStatus.Reviewed && r.Status != ReviewStatus.Pending).ToList();
                var onGoingList = new List<TeamReviewHistoryDTO>();
                foreach (var review in reviewDetails)
                {
                    var employeeId = review.EmployeeId;
                    if (!groupedReviews.TryGetValue(employeeId, out var sortedReviews))
                        return null;

                    var index = sortedReviews.FindIndex(r => r.Id == review.Id);
                    if (index == -1)
                        return null;
                    var dateOfJoining = review.Employee.DateOfJoining;
                    var (reviewStartDate, reviewEndDate) = GetReviewDateRange(index, sortedReviews, dateOfJoining);
                    var formDetail = (await _formRepository.FindByCondition(f => f.Id == review.FormId)).FirstOrDefault();
                    onGoingList.Add(new TeamReviewHistoryDTO
                    {
                        EmployeeId = review.EmployeeId,
                        EmployeeName = review.Employee.User.FullName,
                        JoinedDate = review.Employee.DateOfJoining,
                        ReviewHistory = null,
                        ReviewId = review.Id,
                        ReviewDate = DateOnly.FromDateTime(review.CreatedOn.Value.Date),
                        ReviewStartDate = reviewStartDate,
                        ReviewEndDate = reviewEndDate,
                        SubmittedOn = null,
                        Status = review.Status == ReviewStatus.FormSentToSupervisor && review.FormSaveStatus == FormSaveStatus.Draft
                            ? "In Progress"
                            : review.FormSaveStatus == FormSaveStatus.Save
                                ? "Pending Action"
                                : Enum.GetName(typeof(ReviewStatus), review.Status),
                        FinalRating = null,
                        CompletedDate = null,
                        LastUpdated = reviewLogDetails
                            .Where(rl => rl.ReviewId == review.Id && rl.ReviewStatus == ReviewStatus.FormSentToEmployee && rl.FormSaveStatus != 0)
                            .Select(rl => (DateOnly?)DateOnly.FromDateTime(rl.CreatedOn.Value.DateTime))
                            .FirstOrDefault(),
                        Deadline = reviewLogDetails
                            .Where(rl => rl.ReviewId == review.Id && rl.ReviewStatus == ReviewStatus.FormSentToSupervisor)
                            .Select(rl => (DateOnly?)DateOnly.FromDateTime(rl.CreatedOn.Value.DateTime).AddDays(15))
                            .FirstOrDefault(),
                        ReceivedOn = reviewLogDetails
                            .Where(rl => rl.ReviewId == review.Id && rl.ReviewStatus == ReviewStatus.FormSentToSupervisor)
                            .Select(rl => (DateOnly?)DateOnly.FromDateTime(rl.CreatedOn.Value.DateTime))
                            .FirstOrDefault(),
                        ReviewStatus = review.Status,
                        FormId = formDetail?.Id,
                        FormName = formDetail?.Name,
                    });
                }
                return onGoingList
                    .Where(x => x.ReviewStatus != ReviewStatus.Reviewed && x.ReviewStatus != ReviewStatus.Pending)
                    .ToList();
            }

        }
        private (DateOnly? ReviewStartDate, DateOnly? ReviewEndDate) GetReviewDateRange(
        int index,
        List<Domain.Entities.Reviews> sortedReviews,
        DateOnly? dateOfJoining)
        {
            if (index < 0 || index >= sortedReviews.Count)
            {
                return (null, null);
            }
            DateOnly? reviewStartDate;

            if (index == 0)
            {
                reviewStartDate = dateOfJoining.HasValue
                    ? dateOfJoining
                    : null;
            }
            else
            {
                reviewStartDate = sortedReviews[index - 1].CreatedOn.HasValue
                    ? DateOnly.FromDateTime(sortedReviews[index - 1].CreatedOn.Value.Date)
                    : null;
            }

            var reviewEndDate = sortedReviews[index].CreatedOn.HasValue
                ? DateOnly.FromDateTime(sortedReviews[index].CreatedOn.Value.Date)
                : (DateOnly?)null;

            return (reviewStartDate, reviewEndDate);
        }

        public async Task<ReviewQuestionsDTO> GetFormDetails(string formLabel, string loggedInUserId)
        {
            var isEmployee = false;
            var formDetail = (await _formRepository.FindByCondition(f => f.Name.ToLower() == formLabel.ToLower())).FirstOrDefault() ?? throw new BadRequestException("Form not found.");
            var competencies = (await _competencyReposirtory.FindByCondition(c => c.FormId == formDetail.Id)).ToList();
            var competencyIds = competencies.Select(c => c.Id).ToList();
            var criterias = new List<Criteria>();
            var questions = new List<ReviewQuestions>();
            var loggedInUserDetail = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault();
            var role = (await _userManager.GetRolesAsync(loggedInUserDetail.User)).FirstOrDefault();
            if ((await _reviewsReposirtory.FindByCondition(r => r.FormId == formDetail.Id && r.EmployeeId == loggedInUserDetail.Id)).Any() == true)
            {
                criterias = (await _criteriaReposirtory.FindByCondition(cr => competencyIds.Contains(cr.CompetencyId) && !cr.ForSupervisor)).ToList();
                questions = (await _reviewQuestionsRepository.FindByCondition(q => competencyIds.Contains(q.CompetencyId) && !q.ForSupervisor)).ToList();
            }
            else if (role == RoleHelper.HR ||
                role == RoleHelper.Manager ||
                (await _reviewsReposirtory.FindByCondition(r => r.FormId == formDetail.Id && r.SupervisorId == loggedInUserDetail.Id)).Any() == true)
            {
                criterias = (await _criteriaReposirtory.FindByCondition(cr => competencyIds.Contains(cr.CompetencyId))).ToList();
                questions = (await _reviewQuestionsRepository.FindByCondition(q => competencyIds.Contains(q.CompetencyId))).ToList();
            }
            else
            {
                throw new BadRequestException("Invalid Role.");
            }

            var response = new ReviewQuestionsDTO
            {
                FormLabel = formLabel,
                Competencies = competencies.Select(c => new CompetencyDTO
                {
                    CompetencyId = c.Id,
                    CompetencyName = c.Name,
                    Questions = criterias.Where(cr => cr.CompetencyId == c.Id).Select(x => new CriteriaDTO
                    {
                        QuestionId = x.Id,
                        Name = x.Name,
                        Order = x.Order,
                        StartingScore = x.StartingScore,
                        EndingScore = x.EndingScore,
                        Interval = x.Interval,
                        QuestionType = Enum.GetName(typeof(CriteriaType), 2),
                        IsRequired = x.IsRequired
                    }).ToList()
                    .Union(
                    questions.Where(q => q.CompetencyId == c.Id).Select(q => new CriteriaDTO
                    {
                        QuestionId = q.Id,
                        Name = q.Questions,
                        Order = q.Order,
                        StartingScore = null,
                        EndingScore = null,
                        Interval = null,
                        QuestionType = Enum.GetName(typeof(CriteriaType), 1),
                        IsRequired = q.IsRequired
                    }).ToList()
                   ).OrderBy(x => x.Order).ToList()
                }).Where(c => c.Questions.Any()).ToList()
            };
            return response;
        }

        public async Task<EmployeeReviewResponseDTO> GetFilledReviewDetails(int reviewId, string loggedInUserId)
        {
            bool isReviewee = true;
            var loggedInUser = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).Include(e => e.User).FirstOrDefault() ?? throw new BadRequestException("User not found.");
            var role = (await _userManager.GetRolesAsync(loggedInUser.User)).FirstOrDefault();
            var reviewDetail = (await _reviewsReposirtory.FindByCondition(r => r.Id == reviewId))
                .Include(r => r.Employee)
                    .ThenInclude(r => r.User)
                .Include(r => r.Employee)
                    .ThenInclude(r => r.Designation)
                .Include(r => r.Employee)
                    .ThenInclude(r => r.Department)
                .Include(r => r.Supervisor)
                    .ThenInclude(r => r.User)
                    .AsNoTracking()
                    .FirstOrDefault() ?? throw new Exception("Review not initialized.");
            var supervisorDetail = (await _employeeRepository.FindByCondition(e => e.Id == reviewDetail.SupervisorId)).Include(e => e.User).FirstOrDefault();
            if (loggedInUser.Id != reviewDetail.EmployeeId && loggedInUser.Id != reviewDetail.SupervisorId)
            {
                throw new BadRequestException("Invalid User.");
            }
            if (loggedInUser.Id == reviewDetail.SupervisorId)
            {
                isReviewee = false;
            }
            var reviews = (await _reviewsReposirtory.FindByCondition(r => r.EmployeeId == reviewDetail.EmployeeId)).OrderBy(r => r.CreatedOn).ToList();
            var index = reviews.FindIndex(r => r.Id == reviewDetail.Id);
            var (reviewStartDate, reviewEndDate) = GetReviewDateRange(index, reviews, reviewDetail.Employee.DateOfJoining);
            var formDetail = (await _formRepository.FindByCondition(f => f.Id == reviewDetail.FormId)).FirstOrDefault();
            if (reviewDetail.Status == ReviewStatus.Pending)
            {
                throw new BadRequestException("Review not initiated yet.");
            }
            if (reviewDetail.Status == ReviewStatus.FormSentToEmployee && loggedInUser.Id == reviewDetail.SupervisorId)
            {
                return new EmployeeReviewResponseDTO
                {
                    EmployeeId = reviewDetail.Employee.Id,
                    Name = reviewDetail.Employee.User.FullName,
                    Email = reviewDetail.Employee.User.Email,
                    JoiningDate = reviewDetail.Employee?.DateOfJoining,
                    Departmnet = reviewDetail.Employee.Department.DepartmentName,
                    Designation = reviewDetail.Employee.Designation.Type,
                    ReviewId = reviewId,
                    ReviewType = reviewDetail.Type,
                    ReviewDate = DateOnly.FromDateTime(reviewDetail.CreatedOn.Value.Date),
                    ReviewStartDate = reviewStartDate,
                    ReviewEndDate = reviewEndDate,
                    SupervisorName = supervisorDetail.User.FullName,
                    FormId = formDetail?.Id,
                    FormName = formDetail?.Name,
                    Status = EnumHelper.GetDisplayString(reviewDetail.Status),
                    Competencies = null,
                };
            }
            var reviewlogs = (await _reviewLogRepository.FindByCondition(rl => rl.ReviewId == reviewDetail.Id)).ToList();
            var competencyList = (await _competencyReposirtory.FindByCondition(c => c.FormId == formDetail.Id)).ToList();
            var competencyIds = competencyList.Select(c => c.Id).ToList();
            var criteriaList = (await _criteriaReposirtory.FindByCondition(cr => competencyIds.Contains(cr.CompetencyId))).ToList();
            var performanceEvaluationList = (await _performanceEvaluationRepository.FindByCondition(pe => pe.ReviewId == reviewId)).ToList();
            var questionList = (await _reviewQuestionsRepository.FindByCondition(q => competencyIds.Contains(q.CompetencyId))).ToList();
            if (isReviewee)
            {
                criteriaList = criteriaList.Where(rq => !rq.ForSupervisor).ToList();
                questionList = questionList.Where(rq => !rq.ForSupervisor).ToList();
            }
            var reviewQuestionIds = questionList.Select(rq => rq.Id);
            var reviewAnswers = (await _reviewAnswersRepository.FindByCondition(ra => ra.ReviewId == reviewId && reviewQuestionIds.Contains(ra.QuestionId))).ToList();
            var competencies = competencyList.Select(c => new EmployeeCompentencyResponseDTO
            {
                CompetencyId = c.Id,
                CompetencyName = c.Name,
                Questions = criteriaList.Where(p => p.CompetencyId == c.Id).Select(p => new EmployeeQuestionResponseDTO
                {
                    QuestionId = p.Id,
                    Name = p.Name,
                    Order = p.Order,
                    StartingScore = p.StartingScore,
                    EndingScore = p.EndingScore,
                    Interval = p.Interval,
                    QuestionType = Enum.GetName(typeof(CriteriaType), 2),
                    Answer = performanceEvaluationList.Count() > 0 ? performanceEvaluationList.Where(pe => pe.CriteriaId == p.Id).Select(pe => pe.SelfScore).FirstOrDefault().ToString() : null,
                    SupervisorAnswer = isReviewee ? null : reviewDetail.Status == ReviewStatus.FormSentToSupervisor && reviewDetail.FormSaveStatus == FormSaveStatus.Save ? null :
                        performanceEvaluationList.Where(pe => pe.CriteriaId == p.Id).Select(pe => pe.SupervisorScore).FirstOrDefault().ToString()
                }).OrderBy(p => p.Order).ToList()
                    .Union(questionList.Where(q => q.CompetencyId == c.Id).Select(p => new EmployeeQuestionResponseDTO
                    {
                        QuestionId = p.Id,
                        Name = p.Questions,
                        Order = p.Order,
                        StartingScore = null,
                        EndingScore = null,
                        Interval = null,
                        QuestionType = Enum.GetName(typeof(CriteriaType), 1),
                        Answer = reviewAnswers.Count() > 0 ? reviewAnswers.Where(ra => ra.QuestionId == p.Id).Select(ra => ra.Answer).FirstOrDefault() : null,
                        SupervisorAnswer = isReviewee ? null : role == RoleHelper.HR && reviewDetail.FormSaveStatus == FormSaveStatus.Draft ? null :
                            reviewAnswers.Where(ra => ra.QuestionId == p.Id && ra.AnswerById == supervisorDetail.Id).Select(ra => ra.Answer).FirstOrDefault() ?? null
                    })).OrderBy(p => p.Order).ToList(),
                AvgQuestionSelfScore = performanceEvaluationList.Count() > 0 ? Math.Round(criteriaList.Where(p => p.CompetencyId == c.Id)
                                .SelectMany(p => performanceEvaluationList.Where(pe => pe.CriteriaId == p.Id)
                                    .Select(pe => pe.SelfScore))
                                .DefaultIfEmpty(0)
                                .Average(), 2) : null,
                AvgQuestionSupervisorScore = isReviewee ? null : reviewDetail.Status == ReviewStatus.FormSentToSupervisor && reviewDetail.FormSaveStatus == FormSaveStatus.Save ? null :
                                Math.Round(criteriaList.Where(p => p.CompetencyId == c.Id)
                                .SelectMany(p => performanceEvaluationList.Where(pe => pe.CriteriaId == p.Id)
                                    .Select(pe => pe.SupervisorScore))
                                .DefaultIfEmpty(0)
                                .Average(), 2)
            }).ToList();
            competencies = competencies?
                    .Select(c => c?.Questions?.Count > 0 ? c : null)
                    .Where(c => c != null)
                    .ToList();
            var result = new EmployeeReviewResponseDTO
            {
                EmployeeId = reviewDetail.Employee.Id,
                Name = reviewDetail.Employee.User.FullName,
                Email = reviewDetail.Employee.User.Email,
                JoiningDate = reviewDetail.Employee?.DateOfJoining,
                Departmnet = reviewDetail.Employee.Department.DepartmentName,
                Designation = reviewDetail.Employee.Designation.Type,
                ReviewId = reviewId,
                ReviewType = reviewDetail.Type,
                ReviewDate = DateOnly.FromDateTime(reviewDetail.CreatedOn.Value.Date),
                ReviewStartDate = reviewStartDate,
                ReviewEndDate = reviewEndDate,
                ReceivedDate = isReviewee ? reviewlogs.Where(rl => rl.ReviewStatus == ReviewStatus.FormSentToEmployee && rl.FormSaveStatus == 0)?.Select(rl => DateOnly.FromDateTime(rl.CreatedOn.Value.Date)).FirstOrDefault() :
                            reviewlogs.Where(rl => rl.ReviewStatus == ReviewStatus.FormSentToSupervisor && rl.FormSaveStatus == FormSaveStatus.Save)?.Select(rl => DateOnly.FromDateTime(rl.CreatedOn.Value.Date)).FirstOrDefault(),
                SubmissionDate = isReviewee ? reviewlogs.Where(rl => rl.ReviewStatus == ReviewStatus.FormSentToEmployee && rl.FormSaveStatus == 0)?.Select(rl => DateOnly.FromDateTime(rl.CreatedOn.Value.Date).AddDays(15)).FirstOrDefault() :
                            reviewlogs.Where(rl => rl.ReviewStatus == ReviewStatus.FormSentToSupervisor && rl.FormSaveStatus == FormSaveStatus.Save)?.Select(rl => DateOnly.FromDateTime(rl.CreatedOn.Value.Date).AddDays(15)).FirstOrDefault(),
                SubmittedDate = isReviewee && reviewDetail.Status != ReviewStatus.FormSentToEmployee ? reviewlogs.Where(rl => rl.ReviewStatus == ReviewStatus.FormSentToSupervisor && rl.FormSaveStatus == FormSaveStatus.Save)?.Select(rl => DateOnly.FromDateTime(rl.CreatedOn.Value.Date)).FirstOrDefault() :
                            !isReviewee && (reviewDetail.Status != ReviewStatus.FormSentToEmployee && reviewDetail.Status != ReviewStatus.FormSentToSupervisor) ? reviewlogs.Where(rl => rl.ReviewStatus == ReviewStatus.FormReceived)?.Select(rl => DateOnly.FromDateTime(rl.CreatedOn.Value.Date).AddDays(15)).FirstOrDefault() : null,
                SupervisorName = supervisorDetail.User.FullName,
                FormId = formDetail?.Id,
                FormName = formDetail?.Name,
                Status = (isReviewee && reviewDetail.Status == ReviewStatus.FormSentToEmployee && reviewDetail.FormSaveStatus == null) || (!isReviewee && reviewDetail.Status == ReviewStatus.FormSentToSupervisor && reviewDetail.FormSaveStatus == FormSaveStatus.Save)
                ? "Pending Action" : (isReviewee && reviewDetail.Status == ReviewStatus.FormSentToEmployee && reviewDetail.FormSaveStatus == FormSaveStatus.Draft) || (!isReviewee && reviewDetail.Status == ReviewStatus.FormSentToSupervisor && reviewDetail.FormSaveStatus == FormSaveStatus.Draft) ? "In Progress" :
                EnumHelper.GetDisplayString(reviewDetail.Status),
                FormSaveStatus = (reviewDetail.Status == ReviewStatus.FormSentToEmployee || reviewDetail.Status == ReviewStatus.FormSentToSupervisor) && reviewDetail.FormSaveStatus != null ? Enum.GetName(typeof(FormSaveStatus), reviewDetail.FormSaveStatus) : null,
                Competencies = competencies,
                TotalSelfScore = performanceEvaluationList.Count() > 0 ?
                                        performanceEvaluationList.Where(pe => pe.ReviewId == reviewId).Select(pe => pe.SelfScore).Sum() : null,
                AverageSelfScore = performanceEvaluationList.Count() > 0 ?
                                        Math.Round((decimal)performanceEvaluationList
                                       .Where(pe => pe.ReviewId == reviewId)
                                       .Select(pe => pe.SelfScore)
                                       .DefaultIfEmpty(0)
                                       .Average(), 2) : null,
                TotalSupervisorScore = isReviewee ? null : reviewDetail.Status == ReviewStatus.FormSentToSupervisor && reviewDetail.FormSaveStatus == FormSaveStatus.Save ? null :
                                        performanceEvaluationList.Where(pe => pe.ReviewId == reviewId).Select(pe => pe.SupervisorScore).Sum(),
                AverageSupervisorScore = isReviewee ? null : reviewDetail.Status == ReviewStatus.FormSentToSupervisor && reviewDetail.FormSaveStatus == FormSaveStatus.Save ? null :
                                        Math.Round((decimal)performanceEvaluationList
                                       .Where(pe => pe.ReviewId == reviewId)
                                       .Select(pe => pe.SupervisorScore)
                                       .DefaultIfEmpty(0)
                                       .Average(), 2),
                TotalEmployeeQuestionScore = criteriaList.Where(c => !c.ForSupervisor).Select(c => c.EndingScore).Sum(),
                TotalSupervisorQuestionScore = criteriaList.Select(c => c.EndingScore).Sum()
            };

            return result;
        }

        public async Task<string> AddToPending(string type, int employeeId)
        {
            DateOnly today = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            var employeeDetails = (await _employeeRepository.FindByCondition(e => e.Id == employeeId)).Include(e => e.User).FirstOrDefault();
            if (employeeDetails == null)
            {
                throw new Exception("Employee not found.");
            }
            if (today >= employeeDetails.ReviewDate.AddDays(-10))
            {
                var hr = (await _userManager.GetUsersInRoleAsync("HR")).FirstOrDefault() ?? throw new Exception("HR not found.");
                var hrDetails = (await _employeeRepository.FindByCondition(e => e.UserId == hr.Id)).FirstOrDefault();
                if (hrDetails == null)
                {
                    throw new Exception("HR not found.");
                }

                var review = new Domain.Entities.Reviews()
                {
                    TotalScore = 0,
                    AvgScoreSelf = 0,
                    AvgScoreSupervisor = 0,
                    Type = type,
                    EmployeeId = employeeId,
                    SupervisorId = (await _supervisorRepository.FindByCondition(s => s.EmployeeId == employeeId)).FirstOrDefault().SupervisorId,
                    HRId = hrDetails.Id,
                    FormId = null,
                    Status = ReviewStatus.Pending,
                    CreatedOn = DateTimeOffset.Now,
                    CreatedBy = ReviewHelper.System
                };
                await _reviewsReposirtory.Create(review);
                await _reviewsReposirtory.SaveChanges();
                return ($"Review for {employeeDetails.User.FullName} has been initiated.");
            }
            throw new Exception("Review cannot be initiated yet.");
        }

        public async Task<string> SendFormToEmployee(int ReviewId, int formId, string loggedInUserId, string? redirectionUrl)
        {
            var formDetail = (await _formRepository.FindByCondition(f => f.Id == formId && f.Status == FormStatus.Saved)).FirstOrDefault() ?? throw new BadRequestException("Drafted Form cannot be sent to the employee.");
            var reviewDetail = (await _reviewsReposirtory.FindByCondition(r => r.Id == ReviewId)).Include(e => e.Employee).ThenInclude(e => e.User).FirstOrDefault() ?? throw new BadRequestException("Review not found.");
            if (reviewDetail.Status == ReviewStatus.Pending)
            {
                reviewDetail.FormId = formId;
                reviewDetail.Status = ReviewStatus.FormSentToEmployee;
                reviewDetail.CreatedOn = DateTimeOffset.Now;
                reviewDetail.CreatedBy = loggedInUserId;
                await _reviewsReposirtory.Update(reviewDetail);
                await _reviewsReposirtory.SaveChanges();
                await _hubContext.Clients.User(reviewDetail.Employee.UserId)
                                           .SendAsync("ReceiveNotification", "Review has been initiated.");
                var employeeNotification = new Domain.Entities.Notifications()
                {
                    Title = "Employee review",
                    Message = "Review has been initiated.",
                    UserId = reviewDetail.Employee.UserId,
                    NotificationType = Domain.Enum.NotificationType.Alert,
                    Source = Domain.Enum.NotificationSource.EmployeeReview,
                    SourceId = reviewDetail.Id.ToString(),  // Link notification to specific vacancy
                    RedirectionUrl = $"api/Reviews/review-id/{reviewDetail.Id}",
                    CreatedBy = reviewDetail.CreatedBy,
                    CreatedOn = DateTimeOffset.Now,
                };
                await _notificationRepository.Create(employeeNotification);
                await _notificationRepository.SaveChanges();

                await _reviewLogRepository.Create(new ReviewLog
                {
                    ReviewId = reviewDetail.Id,
                    ReviewStatus = ReviewStatus.FormSentToEmployee,
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTimeOffset.Now
                });
                await _reviewLogRepository.SaveChanges();
                _ = Task.Run(async () => await SendReviewUpdatesEmail(new List<string> { reviewDetail.Employee.User.Email }, reviewDetail, reviewDetail.Status, redirectionUrl));

                return ($"Review has been initiated and the form has been sent to the employee({reviewDetail.Employee.User.FullName}).");
            }
            else
            {
                throw new Exception("Only pending reviews can be initiated and then the form will be sent to the employee.");
            }
        }

        public async Task<List<EmployeeReviewDTO>> GetEmployeesToBeReviewed()

        {
            DateOnly dateOnly = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            var employeeReviewDetails = (await _employeeRepository.FindAll())
                .Include(e => e.User)
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .Where(e => (dateOnly >= e.ReviewDate.AddDays(-10) && dateOnly <= e.ReviewDate) && e.User.IsActive == true).Select(x => new EmployeeReviewDTO
                {
                    EmployeeId = x.Id,
                    Name = x.User.FullName,
                    Designation = x.Designation.Type,
                    Department = x.Department.DepartmentName,
                    ReviewDate = x.ReviewDate,
                    ReviewId = null,
                    CreatedBy = x.CreatedBy,
                }).ToList();
            foreach (var data in employeeReviewDetails)
            {
                var reviewDateAsDateTime = data.ReviewDate.ToDateTime(TimeOnly.MinValue);
                var review = (await _reviewsReposirtory
                                     .FindByCondition(r =>
                                         r.EmployeeId == data.EmployeeId &&
                                         r.CreatedOn.HasValue &&
                                         r.CreatedOn.Value >= reviewDateAsDateTime.AddDays(-10) &&
                                         r.Status != ReviewStatus.Reviewed))
                                      .FirstOrDefault();
                if (review != null)
                {
                    data.ReviewId = review.Id;
                }

                continue;
            }
            return employeeReviewDetails.Where(e => e.ReviewId == null).ToList();

        }

        public async Task NotifyEmployeeReviews(List<Domain.Entities.Reviews> responses)
        {
            DateOnly dateOnly = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);
            var hrEmails = (await _userManager.GetUsersInRoleAsync("HR")).Select(x => x.Email).ToList();
            foreach (var response in responses)
            {
                var reviewDateAsDateTime = response.Employee.ReviewDate.ToDateTime(TimeOnly.MinValue);
                if (dateOnly >= response.Employee.ReviewDate.AddDays(-10) && dateOnly < response.Employee.ReviewDate.AddDays(-3))
                {
                    var notification = (await _notificationRepository
                    .FindByCondition(n => n.SourceId == response.Id.ToString()
                        && n.Source == Domain.Enum.NotificationSource.EmployeeReview))
                        .ToList()
                        .Where(n => DateOnly.FromDateTime(n.CreatedOn.Value.DateTime) >= response.Employee.ReviewDate.AddDays(-10)
                                 && DateOnly.FromDateTime(n.CreatedOn.Value.DateTime) <= response.Employee.ReviewDate)
                        .OrderByDescending(n => n.CreatedOn)
                        .FirstOrDefault();

                    if (notification == null)
                    {
                        await EmployeesReviewNotification($"{response.Employee.User.FullName}'s review is in {response.Employee.ReviewDate}.", response, response.Id);
                        _ = Task.Run(async () => await SendReviewEmail(hrEmails, response));
                    }
                    continue;
                }
                else if (dateOnly >= response.Employee.ReviewDate.AddDays(-3) && dateOnly < response.Employee.ReviewDate)
                {
                    var notification = (await _notificationRepository
                    .FindByCondition(n => n.SourceId == response.Id.ToString()
                        && n.Source == Domain.Enum.NotificationSource.EmployeeReview))
                        .ToList()
                        .Where(n => DateOnly.FromDateTime(n.CreatedOn.Value.DateTime) >= response.Employee.ReviewDate.AddDays(-3)
                         && DateOnly.FromDateTime(n.CreatedOn.Value.DateTime) <= response.Employee.ReviewDate) // In-memory filtering
                        .OrderByDescending(n => n.CreatedOn)
                        .FirstOrDefault();
                    if (notification == null)
                    {
                        await EmployeesReviewNotification($"{response.Employee.User.FullName}'s review is in {response.Employee.ReviewDate}.", response, response.Id);
                        _ = Task.Run(async () => await SendReviewEmail(hrEmails, response));
                    }
                    continue;
                }
                else if (dateOnly == response.Employee.ReviewDate)
                {
                    var notification = (await _notificationRepository
                   .FindByCondition(n => n.SourceId == response.Id.ToString()
                       && n.Source == Domain.Enum.NotificationSource.EmployeeReview))
                       .ToList()
                       .Where(n => DateOnly.FromDateTime(n.CreatedOn.Value.DateTime) == response.Employee.ReviewDate
                        && DateOnly.FromDateTime(n.CreatedOn.Value.DateTime) <= response.Employee.ReviewDate) // In-memory filtering
                       .OrderByDescending(n => n.CreatedOn)
                       .FirstOrDefault();
                    if (notification == null)
                    {
                        await EmployeesReviewNotification($"{response.Employee.User.FullName}'s review is in {response.Employee.ReviewDate}.", response, response.Id);
                        _ = Task.Run(async () => await SendReviewEmail(hrEmails, response));
                    }
                    continue;
                }
            }
        }

        public async Task<string> SelfAssessment(int reviewId, EmployeeReviewCriteriaDTO dto, FormSaveStatus formSaveStatus, string loggedInUserId, List<string> errors)
        {
            var employee = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).FirstOrDefault();
            if (employee == null)
            {
                errors.Add("Employee not found.");
                return string.Join(", ", errors);
            }
            var review = (await _reviewsReposirtory.FindByCondition(r => r.EmployeeId == employee.Id)).FirstOrDefault();
            if (review != null)
            {
                if (review.Status == ReviewStatus.FormSentToEmployee)
                {
                    await CheckForDublicates(reviewId, dto, formSaveStatus, loggedInUserId, errors, false, employee.Id);
                    if (errors.Count > 0)
                    {
                        return string.Join(", ", errors);
                    }
                    if (formSaveStatus == FormSaveStatus.Draft)
                    {
                        return ("Self Assessment has been drafted.");
                    }
                    return ("Self Assessment has been saved successfully.");
                }
                errors.Add("Either the assessment has already been filled or not initiated yet.");
                return (string.Join(", ", errors));
            }
            errors.Add("Only the employee who's review has been initiated can perform the assessment.");
            return (string.Join(", ", errors));
        }
        public async Task<string> SupervisorAssessment(int reviewId, EmployeeReviewCriteriaDTO dto, FormSaveStatus formSaveStatus, string loggedInUserId, List<string> errors)
        {
            var employee = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).FirstOrDefault();
            if (employee == null)
            {
                errors.Add("Employee not found.");
                return string.Join(", ", errors);
            }
            var review = (await _reviewsReposirtory.FindByCondition(r => r.SupervisorId == employee.Id && r.Id == reviewId)).FirstOrDefault();
            if (review != null)
            {
                if (review.Status == ReviewStatus.FormSentToSupervisor)
                {
                    await CheckForDublicates(reviewId, dto, formSaveStatus, loggedInUserId, errors, true, employee.Id);
                    if (errors.Count > 0)
                    {
                        return string.Join(", ", errors);
                    }
                    if (formSaveStatus == FormSaveStatus.Draft)
                    {
                        return ("Supervisor Assessment has been drafted.");
                    }
                    return ("Supervisor Assessment has been saved successfully.");
                }
                errors.Add("Either the assessment has already been filled or the employee has not filled the review form yet.");
                return string.Join(", ", errors);
            }
            errors.Add("Only the supervisor of the employee who's review has been initiated can perform the assessment.");
            return string.Join(", ", errors);
        }
        public async Task<string> ScheduleMeeting(int reviewId, DateOnly meetingDate, string loggedInUserId, string? redirectionUrl)
        {
            var reviewDetails = (await _reviewsReposirtory.FindByCondition(r => r.Id == reviewId))
                .Include(r => r.Employee)
                .ThenInclude(r => r.User)
                .FirstOrDefault() ?? throw new Exception("Review not found.");
            if (reviewDetails.Status == ReviewStatus.FormReceived || reviewDetails.Status == ReviewStatus.MeetingScheduled)
            {
                reviewDetails.Status = ReviewStatus.MeetingScheduled;
                reviewDetails.MeetingDate = meetingDate;
                reviewDetails.UpdatedOn = DateTimeOffset.Now;
                reviewDetails.UpdatedBy = loggedInUserId;
                await _reviewsReposirtory.Update(reviewDetails);
                await _reviewsReposirtory.SaveChanges();
                await _reviewLogRepository.Create(new ReviewLog
                {
                    ReviewId = reviewId,
                    ReviewStatus = ReviewStatus.MeetingScheduled,
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTimeOffset.Now
                });
                await _reviewLogRepository.SaveChanges();
                await _hubContext.Clients.User(reviewDetails.Employee.UserId)
                                          .SendAsync("ReceiveNotification", "Review meeting has been scheduled.");
                var employeeNotification = new Domain.Entities.Notifications()
                {
                    Title = "Employee review",
                    Message = "Review meeting has been scheduled.",
                    UserId = reviewDetails.Employee.UserId,
                    NotificationType = Domain.Enum.NotificationType.Alert,
                    Source = Domain.Enum.NotificationSource.EmployeeReview,
                    SourceId = reviewDetails.Id.ToString(),
                    RedirectionUrl = "",
                    CreatedBy = reviewDetails.CreatedBy,
                    CreatedOn = DateTimeOffset.Now,
                };
                await _notificationRepository.Create(employeeNotification);
                await _notificationRepository.SaveChanges();
                _ = Task.Run(async () => await SendReviewUpdatesEmail(new List<string> { reviewDetails.Employee.User.Email }, reviewDetails, reviewDetails.Status, redirectionUrl));
                return ($"The meeting has been scheduled for {meetingDate}.");
            }
            else
            {
                throw new Exception("The meeting can be only scheduled if the form is received by the HR.");
            }
        }
        public async Task<string> ReviewConfirmation(int reviewId, DateOnly nextreviewDate, string loggedInUserId)
        {
            var reviewDetail = (await _reviewsReposirtory.FindByCondition(r => r.Id == reviewId)).FirstOrDefault() ?? throw new Exception("Review not found.");
            if (reviewDetail.Status == Domain.Enum.ReviewStatus.MeetingScheduled)
            {
                reviewDetail.Status = Domain.Enum.ReviewStatus.Reviewed;
                reviewDetail.UpdatedOn = DateTimeOffset.Now;
                reviewDetail.UpdatedBy = loggedInUserId;
                await _reviewsReposirtory.Update(reviewDetail);
                await _reviewsReposirtory.SaveChanges();
                var employeeDetail = (await _employeeRepository.FindByCondition(e => e.Id == reviewDetail.EmployeeId)).Include(e => e.User).FirstOrDefault() ?? throw new Exception("Employee not found");
                employeeDetail.ReviewDate = nextreviewDate;
                await _employeeRepository.Update(employeeDetail);
                await _employeeRepository.SaveChanges();
                await _reviewLogRepository.Create(new ReviewLog
                {
                    ReviewId = reviewDetail.Id,
                    ReviewStatus = ReviewStatus.Reviewed,
                    CreatedBy = loggedInUserId,
                    CreatedOn = DateTimeOffset.Now
                });
                await _reviewLogRepository.SaveChanges();
                await _hubContext.Clients.User(reviewDetail.Employee.UserId)
                           .SendAsync("ReceiveNotification", $"Review has been completed and your next review date is {nextreviewDate}.");
                var employeeNotification = new Domain.Entities.Notifications()
                {
                    Title = "Employee review",
                    Message = $"Review has been completed and your next review date is {nextreviewDate}.",
                    UserId = reviewDetail.Employee.UserId,
                    NotificationType = Domain.Enum.NotificationType.Info,
                    Source = Domain.Enum.NotificationSource.EmployeeReview,
                    SourceId = reviewDetail.Id.ToString(),
                    RedirectionUrl = "",
                    CreatedBy = reviewDetail.CreatedBy,
                    CreatedOn = DateTimeOffset.Now,
                };
                await _notificationRepository.Create(employeeNotification);
                await _notificationRepository.SaveChanges();

                return ($"Review of {employeeDetail.User.FullName} has been completed.");
            }
            throw new Exception("Review assessment hasnot been completed yet.");
        }

        public async Task<PagedList<PagedReviewResponse>> FilterReviews(BaseFilter filter, bool isReviewed)
        {
            var reviews = (await _reviewsReposirtory.FindAll())
                .Include(p => p.Employee).ThenInclude(p => p.User)
                .Include(p => p.Employee).ThenInclude(p => p.Designation)
                .Include(p => p.Employee).ThenInclude(p => p.Department)
                .Include(p => p.Supervisor).ThenInclude(p => p.User)
                .Include(p => p.HR).ThenInclude(p => p.User)
                .Include(p => p.Form)
                .Where(p => isReviewed ? p.Status == ReviewStatus.Reviewed : p.Status != ReviewStatus.Reviewed)
                .Select(p =>
            new ReviewsResponse
            {
                Id = p.Id,
                TotalScore = p.TotalScore,
                Type = p.Type,
                AvgScoreSelf = p.AvgScoreSelf,
                AvgScoreSupervisor = p.AvgScoreSupervisor,
                HRId = p.HRId,
                HRName = p.HR.User.FullName,
                EmployeeId = p.EmployeeId,
                EmployeeName = p.Employee.User.FullName,
                SupervisorId = p.SupervisorId,
                SupervisorName = p.Supervisor.User.FullName,
                Status = EnumHelper.GetDisplayString(p.Status),
                ReviewDate = p.Employee.ReviewDate,
                ReviewInitiatedDate = null,
                Designation = p.Employee.Designation.Type,
                Department = p.Employee.Department.DepartmentName,
                MeetingDate = p.MeetingDate,
                FormId = p.Form?.Id,
                FormName = p.Form?.Name ?? null
            }).ToList();
            foreach (var data in reviews)
            {
                var reviewLog = (await _reviewLogRepository.FindByCondition(rl => rl.ReviewId == data.Id && rl.ReviewStatus == ReviewStatus.FormSentToEmployee)).FirstOrDefault();
                if (reviewLog != null)
                {
                    data.ReviewInitiatedDate = DateOnly.FromDateTime(reviewLog.CreatedOn.Value.Date);
                    continue;
                }
                continue;
            }
            var ongoingCount = !isReviewed ? reviews.Count() : (await _reviewsReposirtory.FindByCondition(r => r.Status != ReviewStatus.Reviewed)).Count();
            var compeletedCount = isReviewed ? reviews.Count() : (await _reviewsReposirtory.FindByCondition(r => r.Status == ReviewStatus.Reviewed)).Count();
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                reviews = reviews.Where(x => x.EmployeeName.ToLower().Contains(filter.SearchTerm.ToLower())).ToList();
            }
            int recordsTotal = reviews?.Count() ?? 0;
            var filteredData = reviews?.OrderByDescending(x => x.Id)?.Skip((filter.PageNumber - 1) * filter.PageSize)?.Take(filter.PageSize)?.ToList() ?? new List<ReviewsResponse>();

            return new PagedList<PagedReviewResponse>(new List<PagedReviewResponse>
            {
                new PagedReviewResponse
                {
                    OngoingCount = ongoingCount,
                    CompletedCount = compeletedCount,
                    Reviews = filteredData
                }
            }, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task<List<Domain.Entities.Reviews>> GetEmployeesToBeNotified()
        {
            DateOnly dateOnly = DateOnly.FromDateTime(DateTimeOffset.Now.DateTime);

            var reviews = (await _reviewsReposirtory
                                 .FindByCondition(r => r.Status == ReviewStatus.Pending))
                                 .Include(r => r.Employee)
                                 .Include(r => r.Employee)
                                    .ThenInclude(r => r.Designation)
                                 .Include(r => r.Employee)
                                    .ThenInclude(r => r.Department)
                                 .Include(r => r.Employee)
                                    .ThenInclude(r => r.User)
                                 .ToList();
            return reviews;
        }

        private async Task CheckForDublicates(int reivewId, EmployeeReviewCriteriaDTO dto, FormSaveStatus formSaveStatus, string loggedInUserId, List<string> errors, bool isSupervisor, int employeeId)
        {
            var review = (await _reviewsReposirtory.FindByCondition(r => r.Id == reivewId)).FirstOrDefault();
            if (review == null) throw new BadRequestException("Review details not found.");

            var dtoQuestionIds = dto.Competencies.SelectMany(c => c.Criterias)
                .Where(c => c.QuestionType == CriteriaType.Paragraph)
                .Select(c => c.QuestionId)
                .ToList();

            var dtoCriteriaIds = dto.Competencies.SelectMany(c => c.Criterias)
                .Where(c => c.QuestionType == CriteriaType.Linear)
                .Select(c => c.QuestionId)
                .ToList();
            using (var transaction = _vertexERPDbContext.Database.BeginTransaction())
            {
                try
                {
                    if (!isSupervisor)
                    {
                        var competencyIds = (await _competencyReposirtory.FindByCondition(c => c.FormId == review.FormId)).Select(c => c.Id).ToList();
                        var questions = (await _reviewQuestionsRepository.FindByCondition(c => competencyIds.Contains(c.CompetencyId) && !c.ForSupervisor)).ToList();
                        var questionCompetencyIds = questions.Select(q => q.CompetencyId).ToList();
                        var criterias = (await _criteriaReposirtory.FindByCondition(c => competencyIds.Contains(c.CompetencyId) && !c.ForSupervisor)).ToList();
                        var criteriaCompetencyIds = criterias.Select(cr => cr.CompetencyId).ToList();

                        var validCompetencyIds = competencyIds
                            .Intersect(criteriaCompetencyIds)
                            .Union(questionCompetencyIds)
                            .ToList();
                        var dtoCompetencyIds = dto.Competencies.Select(c => c.CompetencyId).ToList();
                        var duplicateCompetencies = dtoCompetencyIds.GroupBy(id => id)
                                                 .Where(g => g.Count() > 1)
                                                 .Select(g => g.Key)
                                                 .ToList();
                        if (!duplicateCompetencies.Any())
                        {
                            bool areCompetenciesEqual = !validCompetencyIds.Except(dtoCompetencyIds).Any()
                           && !dtoCompetencyIds.Except(validCompetencyIds).Any();
                            if (areCompetenciesEqual == true)
                            {
                                var questionIds = questions.Where(q => !q.ForSupervisor).Select(q => q.Id).ToList();
                                var duplicateQuestions = dtoQuestionIds.GroupBy(id => id)
                                                       .Where(g => g.Count() > 1)
                                                       .Select(g => g.Key)
                                                       .ToList();
                                if (duplicateQuestions.Any())
                                {
                                    errors.Add($"The following QuestionIDs are duplicated: {string.Join(", ", duplicateQuestions)}");
                                    return;
                                }

                                bool areQuestionsEqual = !questionIds.Except(dtoQuestionIds).Any() && !dtoQuestionIds.Except(questionIds).Any();
                                if (areQuestionsEqual == true)
                                {
                                    await ReviewQuestions(reivewId, dto, formSaveStatus, dtoQuestionIds, errors, employeeId, loggedInUserId);
                                    if (errors.Any())
                                    {
                                        return;
                                    }
                                }
                                else
                                {
                                    if (dtoQuestionIds.Count() > questionIds.Count())
                                    {
                                        var questionIdsExcessive = dtoQuestionIds.Except(questionIds).ToList();
                                        errors.Add($"Question {string.Join(',', questionIdsExcessive)} excessive.");
                                        return;
                                    }
                                    else
                                    {
                                        var questionIdsMissing = questionIds.Except(dtoQuestionIds).ToList();
                                        errors.Add($"Question {string.Join(',', questionIdsMissing)} missing.");
                                        return;
                                    }
                                }
                                var criteriaIds = criterias.Where(c => !c.ForSupervisor).Select(c => c.Id).ToList();
                                var duplicateCriterias = dtoCriteriaIds.GroupBy(id => id)
                                                        .Where(g => g.Count() > 1)
                                                        .Select(g => g.Key)
                                                        .ToList();
                                if (duplicateCriterias.Any())
                                {
                                    errors.Add($"The following QuestionIDs are duplicated: {string.Join(", ", duplicateCriterias)}");
                                    return;
                                }

                                bool areCriteriasEqual = !criteriaIds.Except(dtoCriteriaIds).Any() && !dtoCriteriaIds.Except(criteriaIds).Any();
                                if (areCriteriasEqual == true)
                                {
                                    if (review.FormSaveStatus == null && (formSaveStatus == FormSaveStatus.Save || formSaveStatus == FormSaveStatus.Draft))
                                    {
                                        await PerformanceEvaluation(reivewId, false, dto, formSaveStatus, dtoCriteriaIds, loggedInUserId, errors);
                                    }
                                    else
                                    {
                                        await UpdatePerformanceEvaluation(reivewId, false, dto, formSaveStatus, dtoCriteriaIds, loggedInUserId, errors);
                                    }
                                    if (errors.Any())
                                    {
                                        return;
                                    }
                                }
                                else
                                {
                                    if (dtoCriteriaIds.Count() > criteriaIds.Count())
                                    {
                                        var criteriaIdsExcessive = dtoCriteriaIds.Except(criteriaIds).ToList();
                                        errors.Add($"Question {string.Join(',', criteriaIdsExcessive)} excessive.");
                                        return;
                                    }
                                    else
                                    {
                                        var criteriaIdsMissing = criteriaIds.Except(dtoCriteriaIds).ToList();
                                        errors.Add($"Question {string.Join(',', criteriaIdsMissing)} missing.");
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                if (dtoCompetencyIds.Count() > validCompetencyIds.Count())
                                {
                                    var competencyIdsExcessive = dtoCompetencyIds.Except(validCompetencyIds).ToList();
                                    errors.Add($"Competency {string.Join(',', competencyIdsExcessive)} excessive.");
                                    return;
                                }
                                else
                                {
                                    var competencyIdsMissing = validCompetencyIds.Except(dtoCompetencyIds).ToList();
                                    errors.Add($"Competency {string.Join(',', competencyIdsMissing)} missing.");
                                    return;
                                }
                            }
                        }
                        else
                        {
                            errors.Add($"Duplicate competencies found. CompetencyIds = {string.Join(", ", duplicateCompetencies)}");
                            return;
                        }
                    }
                    else
                    {
                        var competencyIds = (await _competencyReposirtory.FindByCondition(c => c.FormId == review.FormId)).Select(c => c.Id).ToList();
                        var questions = (await _reviewQuestionsRepository.FindByCondition(c => competencyIds.Contains(c.CompetencyId))).ToList();
                        var questionCompetencyIds = questions.Select(q => q.CompetencyId).ToList();
                        var criterias = (await _criteriaReposirtory.FindByCondition(c => competencyIds.Contains(c.CompetencyId))).ToList();
                        var criteriaCompetencyIds = criterias.Select(cr => cr.CompetencyId).ToList();

                        var validCompetencyIds = competencyIds
                            .Intersect(criteriaCompetencyIds)
                            .Union(questionCompetencyIds)
                            .ToList();
                        var dtoCompetencyIds = dto.Competencies.Select(c => c.CompetencyId).ToList();
                        var duplicateCompetencies = dtoCompetencyIds.GroupBy(id => id)
                                                 .Where(g => g.Count() > 1)
                                                 .Select(g => g.Key)
                                                 .ToList();
                        if (!duplicateCompetencies.Any())
                        {
                            bool areCompetenciesEqual = !validCompetencyIds.Except(dtoCompetencyIds).Any()
                           && !dtoCompetencyIds.Except(validCompetencyIds).Any();
                            if (areCompetenciesEqual == true)
                            {
                                var questionIds = questions.Select(q => q.Id).ToList();
                                var duplicateQuestions = dtoQuestionIds.GroupBy(id => id)
                                                       .Where(g => g.Count() > 1)
                                                       .Select(g => g.Key)
                                                       .ToList();
                                if (duplicateQuestions.Any())
                                {
                                    errors.Add($"The following QuestionIDs are duplicated: {string.Join(", ", duplicateQuestions)}");
                                    return;
                                }
                                bool areQuestionsEqual = !questionIds.Except(dtoQuestionIds).Any() && !dtoQuestionIds.Except(questionIds).Any();
                                if (areQuestionsEqual == true)
                                {

                                    await ReviewQuestions(reivewId, dto, formSaveStatus, dtoQuestionIds, errors, employeeId, loggedInUserId);
                                    if (errors.Any())
                                    {
                                        return;
                                    }
                                }
                                else
                                {
                                    if (dtoQuestionIds.Count() > questionIds.Count())
                                    {
                                        var questionIdsExcessive = dtoQuestionIds.Except(questionIds).ToList();
                                        errors.Add($"Questions {string.Join(',', questionIdsExcessive)} excessive.");
                                        return;
                                    }
                                    else
                                    {
                                        var questionIdsMissing = questionIds.Except(dtoQuestionIds).ToList();
                                        errors.Add($"Questions {string.Join(',', questionIdsMissing)} missing.");
                                        return;
                                    }
                                }
                                var criteriaIds = criterias.Select(x => x.Id).ToList();
                                var duplicateCriterias = dtoCriteriaIds.GroupBy(id => id)
                                                        .Where(g => g.Count() > 1)
                                                        .Select(g => g.Key)
                                                        .ToList();
                                if (duplicateCriterias.Any())
                                {
                                    errors.Add($"The following QuestionIDs are duplicated: {string.Join(", ", duplicateCriterias)}");
                                    return;
                                }

                                bool areCriteriasEqual = !criteriaIds.Except(dtoCriteriaIds).Any() && !dtoCriteriaIds.Except(criteriaIds).Any();
                                if (areCriteriasEqual == true)
                                {
                                    await UpdatePerformanceEvaluation(reivewId, true, dto, formSaveStatus, dtoCriteriaIds, loggedInUserId, errors);
                                    if (errors.Any())
                                    {
                                        return;
                                    }
                                }
                                else
                                {
                                    if (dtoCriteriaIds.Count() > criteriaIds.Count())
                                    {
                                        var criteriaIdsExcessive = dtoCriteriaIds.Except(criteriaIds).ToList();
                                        errors.Add($"Questions {string.Join(',', criteriaIdsExcessive)} excessive.");
                                        return;
                                    }
                                    else
                                    {
                                        var criteriaIdsMissing = criteriaIds.Except(dtoCriteriaIds).ToList();
                                        errors.Add($"Questions {string.Join(',', criteriaIdsMissing)} missing.");
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                if (dtoCompetencyIds.Count() > validCompetencyIds.Count())
                                {
                                    var competencyIdsExcessive = dtoCompetencyIds.Except(validCompetencyIds).ToList();
                                    errors.Add($"Competency {string.Join(',', competencyIdsExcessive)} excessive.");
                                    return;
                                }
                                else
                                {
                                    var competencyIdsMissing = validCompetencyIds.Except(dtoCompetencyIds).ToList();
                                    errors.Add($"Competency {string.Join(',', competencyIdsMissing)} missing.");
                                    return;
                                }
                            }
                        }
                        else
                        {
                            errors.Add($"Duplicate competencies found. CompetencyIds = {string.Join(", ", duplicateCompetencies)}");
                            return;
                        }
                    }
                    decimal totalScore = 0.0m;
                    decimal AvgTotalScore = 0;
                    if (formSaveStatus == FormSaveStatus.Draft)
                    {
                        totalScore = dto.Competencies.SelectMany(c => c.Criterias).Where(c => c.QuestionType == CriteriaType.Linear && c.Answer != null).Sum(c => decimal.Parse(c.Answer));
                    }
                    else
                    {
                        totalScore = dto.Competencies.SelectMany(c => c.Criterias).Where(c => c.QuestionType == CriteriaType.Linear).Sum(c => decimal.Parse(c.Answer));
                    }
                    if (totalScore > 1)
                    {
                        AvgTotalScore = totalScore / dtoCriteriaIds.Count();
                    }

                    if (review != null)
                    {
                        if (isSupervisor)
                        {
                            review.AvgScoreSupervisor = AvgTotalScore;
                            review.TotalScore = (review.AvgScoreSupervisor + review.AvgScoreSelf);
                            if (formSaveStatus == FormSaveStatus.Save)
                            {
                                review.Status = Domain.Enum.ReviewStatus.FormReceived;
                            }
                            review.FormSaveStatus = formSaveStatus;
                            review.CreatedBy = loggedInUserId;
                            review.CreatedOn = DateTimeOffset.Now;
                            await _reviewsReposirtory.Update(review);
                            await _reviewsReposirtory.SaveChanges();
                            if (formSaveStatus == FormSaveStatus.Save)
                            {
                                await _reviewLogRepository.Create(new ReviewLog
                                {
                                    ReviewId = reivewId,
                                    FormSaveStatus = FormSaveStatus.Save,
                                    ReviewStatus = ReviewStatus.FormReceived,
                                    CreatedBy = loggedInUserId,
                                    CreatedOn = DateTimeOffset.Now
                                });
                            }
                            else
                            {
                                await _reviewLogRepository.Create(new ReviewLog
                                {
                                    ReviewId = reivewId,
                                    FormSaveStatus = FormSaveStatus.Draft,
                                    ReviewStatus = ReviewStatus.FormSentToSupervisor,
                                    CreatedBy = loggedInUserId,
                                    CreatedOn = DateTimeOffset.Now
                                });
                            }
                            await _reviewLogRepository.SaveChanges();
                            var appraisee = (await _reviewsReposirtory.FindByCondition(r => r.SupervisorId == employeeId)).FirstOrDefault();
                            var hrDetails = (await _employeeRepository.FindByCondition(e => e.Id == appraisee.HRId)).Include(e => e.User).FirstOrDefault();
                            await _hubContext.Clients.User(hrDetails.User.Id)
                               .SendAsync("ReceiveNotification", "Supervisor assessment has been completed..");
                            var hrNotification = new Domain.Entities.Notifications()
                            {
                                Title = "Employee review assessment",
                                Message = "Supervisor assessment has been completed.",
                                UserId = hrDetails.User.Id,
                                NotificationType = Domain.Enum.NotificationType.Alert,
                                Source = Domain.Enum.NotificationSource.EmployeeReview,
                                SourceId = review.EmployeeId.ToString(),  // Link notification to specific vacancy
                                RedirectionUrl = $"api/review/employee-id/{review.EmployeeId}",
                                CreatedBy = loggedInUserId,
                                CreatedOn = DateTimeOffset.Now,
                            };
                            await _notificationRepository.Create(hrNotification);
                            await _notificationRepository.SaveChanges();

                        }
                        else if (!isSupervisor)
                        {
                            review.AvgScoreSelf = AvgTotalScore;
                            review.TotalScore = (review.AvgScoreSupervisor + review.AvgScoreSelf);
                            if (formSaveStatus == FormSaveStatus.Save)
                            {
                                review.Status = Domain.Enum.ReviewStatus.FormSentToSupervisor;
                            }
                            review.FormSaveStatus = formSaveStatus;
                            review.UpdatedBy = loggedInUserId;
                            review.UpdatedOn = DateTimeOffset.Now;
                            await _reviewsReposirtory.Update(review);
                            await _reviewsReposirtory.SaveChanges();
                            if (formSaveStatus == FormSaveStatus.Save)
                            {
                                await _reviewLogRepository.Create(new ReviewLog
                                {
                                    ReviewId = reivewId,
                                    FormSaveStatus = FormSaveStatus.Save,
                                    ReviewStatus = ReviewStatus.FormSentToSupervisor,
                                    CreatedBy = loggedInUserId,
                                    CreatedOn = DateTimeOffset.Now
                                });
                            }
                            else
                            {
                                await _reviewLogRepository.Create(new ReviewLog
                                {
                                    ReviewId = reivewId,
                                    FormSaveStatus = FormSaveStatus.Draft,
                                    ReviewStatus = ReviewStatus.FormSentToEmployee,
                                    CreatedBy = loggedInUserId,
                                    CreatedOn = DateTimeOffset.Now
                                });
                            }
                            await _reviewLogRepository.SaveChanges();
                            var appraisee = (await _reviewsReposirtory.FindByCondition(r => r.EmployeeId == employeeId)).FirstOrDefault();
                            var appraiser = (await _employeeRepository.FindByCondition(e => e.Id == appraisee.SupervisorId)).Include(e => e.User).FirstOrDefault();
                            await _hubContext.Clients.User(appraiser.User.Id)
                               .SendAsync("ReceiveNotification", "Employee assessment has been completed.");
                            var supervisorNotification = new Domain.Entities.Notifications()
                            {
                                Title = "Employee review assessment",
                                Message = "Employee assessment has been completed.",
                                UserId = appraiser.User.Id,
                                NotificationType = Domain.Enum.NotificationType.Alert,
                                Source = Domain.Enum.NotificationSource.EmployeeReview,
                                SourceId = review.Id.ToString(),  // Link notification to specific vacancy
                                RedirectionUrl = $"api/Reviews/supervisor-assessment/{review.Id}",
                                CreatedBy = loggedInUserId,
                                CreatedOn = DateTimeOffset.Now,
                            };
                            await _notificationRepository.Create(supervisorNotification);
                            await _notificationRepository.SaveChanges();
                        }
                        else
                        {
                            errors.Add("Assessment sheet has already been filled.");
                            return;
                        }

                        transaction.Commit();
                        return;
                    }
                    else
                    {
                        errors.Add("Review is not initiated yet.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
        }

        private async Task PerformanceEvaluation(int reviewId, bool isSupervisor, EmployeeReviewCriteriaDTO dto, FormSaveStatus formSaveStatus, List<int> dtoCriteriaIds, string loggedInUserId, List<string> errors)
        {
            var addEvaluations = new List<Domain.Entities.PerformanceEvaluation>();
            foreach (var criteriaId in dtoCriteriaIds)
            {
                var question = (await _criteriaReposirtory.FindByCondition(cr => cr.Id == criteriaId)).FirstOrDefault();
                if (formSaveStatus == FormSaveStatus.Save)
                {
                    if (question.IsRequired == true
                                    && string.IsNullOrEmpty(dto.Competencies.SelectMany(c => c.Criterias)
                                        .Where(criteria => criteria.QuestionId == criteriaId)
                                        .Select(criteria => criteria.Answer)
                                        .FirstOrDefault()))
                    {
                        errors.Add("Required question's answer cannot be null.");
                        return;
                    }
                }
                if (!isSupervisor)
                {
                    addEvaluations.Add(new Domain.Entities.PerformanceEvaluation
                    {
                        SelfScore = dto.Competencies.SelectMany(c => c.Criterias)
                        .Where(criteria => criteria.QuestionId == criteriaId)
                        .Select(criteria => (criteria.Answer))
                        .FirstOrDefault() == null ? 0.0m : dto.Competencies.SelectMany(c => c.Criterias)
                        .Where(criteria => criteria.QuestionId == criteriaId)
                        .Select(criteria => decimal.Parse(criteria.Answer))
                        .FirstOrDefault(),
                        CriteriaId = criteriaId,
                        ReviewId = reviewId,
                        CreatedBy = loggedInUserId,
                        CreatedOn = DateTimeOffset.Now
                    });
                }
                else
                {
                    var evalutionDetails = (await _performanceEvaluationRepository.FindByCondition(pe => pe.ReviewId == reviewId && pe.CriteriaId == criteriaId)).FirstOrDefault();
                    evalutionDetails.SupervisorScore = dto.Competencies.SelectMany(c => c.Criterias)
                     .Where(criteria => criteria.QuestionId == criteriaId)
                     .Select(criteria => decimal.Parse(criteria.Answer))
                     .FirstOrDefault();
                    evalutionDetails.UpdatedBy = loggedInUserId;
                    evalutionDetails.UpdatedOn = DateTimeOffset.Now;
                    await _performanceEvaluationRepository.Update(evalutionDetails);
                }
            }
            if (addEvaluations.Any())
            {
                await _performanceEvaluationRepository.AddRange(addEvaluations);
            }
            await _performanceEvaluationRepository.SaveChanges();
        }

        private async Task UpdatePerformanceEvaluation(int reviewId, bool isSupervisor, EmployeeReviewCriteriaDTO dto, FormSaveStatus formSaveStatus, List<int> dtoCriteriaIds, string loggedInUserId, List<string> errors)
        {
            foreach (var criteriaId in dtoCriteriaIds)
            {
                var question = (await _criteriaReposirtory.FindByCondition(cr => cr.Id == criteriaId)).FirstOrDefault();
                if (formSaveStatus == FormSaveStatus.Save)
                {
                    if (question.IsRequired == true
                                    && string.IsNullOrEmpty(dto.Competencies.SelectMany(c => c.Criterias)
                                        .Where(criteria => criteria.QuestionId == criteriaId)
                                        .Select(criteria => criteria.Answer)
                                        .FirstOrDefault()))
                    {
                        errors.Add("Required question's answer cannot be null.");
                        return;
                    }
                }
                var answer = (await _performanceEvaluationRepository.FindByCondition(pe => pe.CriteriaId == criteriaId && pe.ReviewId == reviewId)).FirstOrDefault();
                if (!isSupervisor)
                {
                    answer.SelfScore = dto.Competencies.SelectMany(c => c.Criterias)
                        .Where(criteria => criteria.QuestionId == criteriaId)
                        .Select(criteria => (criteria.Answer))
                        .FirstOrDefault() == null ? 0.0m : dto.Competencies.SelectMany(c => c.Criterias)
                        .Where(criteria => criteria.QuestionId == criteriaId)
                        .Select(criteria => decimal.Parse(criteria.Answer))
                        .FirstOrDefault();
                    answer.UpdatedBy = loggedInUserId;
                    answer.UpdatedOn = DateTimeOffset.Now;
                    await _performanceEvaluationRepository.Update(answer);
                }
                else
                {
                    var evalutionDetails = (await _performanceEvaluationRepository.FindByCondition(pe => pe.ReviewId == reviewId && pe.CriteriaId == criteriaId)).FirstOrDefault();
                    evalutionDetails.SupervisorScore = dto.Competencies.SelectMany(c => c.Criterias)
                        .Where(criteria => criteria.QuestionId == criteriaId)
                        .Select(criteria => (criteria.Answer))
                        .FirstOrDefault() == null ? 0.0m : dto.Competencies.SelectMany(c => c.Criterias)
                        .Where(criteria => criteria.QuestionId == criteriaId)
                        .Select(criteria => decimal.Parse(criteria.Answer))
                        .FirstOrDefault();
                    evalutionDetails.UpdatedBy = loggedInUserId;
                    evalutionDetails.UpdatedOn = DateTimeOffset.Now;
                    await _performanceEvaluationRepository.Update(evalutionDetails);
                }
            }
            await _performanceEvaluationRepository.SaveChanges();
        }

        private async Task ReviewQuestions(int reviewId, EmployeeReviewCriteriaDTO dto, FormSaveStatus formSaveStatus, List<int> dtoQuestionIds, List<string> errors, int employeeId, string loggedInUserId)
        {
            var reviewAnswers = (await _reviewAnswersRepository.FindByCondition(ra => ra.ReviewId == reviewId && ra.AnswerById == employeeId)).ToList();
            var answers = new List<ReviewAnswers>();
            if (!reviewAnswers.Any())
            {
                foreach (var questionId in dtoQuestionIds)
                {
                    var question = (await _reviewQuestionsRepository.FindByCondition(q => q.Id == questionId)).FirstOrDefault();
                    if (formSaveStatus == FormSaveStatus.Save)
                    {
                        if (question.IsRequired == true &&
                        string.IsNullOrEmpty(dto.Competencies.SelectMany(c => c.Criterias)
                            .Where(criteria => criteria.QuestionId == questionId)
                            .Select(criteria => criteria.Answer)
                            .FirstOrDefault()))
                        {
                            errors.Add("Required question's answer cannot be null.");
                            return;
                        }
                    }
                    answers.Add(new ReviewAnswers
                    {
                        ReviewId = reviewId,
                        QuestionId = questionId,
                        Answer = dto.Competencies.SelectMany(c => c.Criterias)
                        .Where(criteria => criteria.QuestionId == questionId)
                        .Select(criteria => criteria.Answer)
                        .FirstOrDefault() ?? "",
                        AnswerById = employeeId,
                        CreatedBy = loggedInUserId,
                        CreatedOn = DateTimeOffset.Now
                    });
                }
                await _reviewAnswersRepository.AddRange(answers);
                await _reviewAnswersRepository.SaveChanges();
            }
            else
            {
                foreach (var questionId in dtoQuestionIds)
                {
                    var question = (await _reviewQuestionsRepository.FindByCondition(q => q.Id == questionId)).FirstOrDefault();
                    if (formSaveStatus == FormSaveStatus.Save)
                    {
                        if (question.IsRequired == true &&
                                    string.IsNullOrEmpty(dto.Competencies.SelectMany(c => c.Criterias)
                                        .Where(criteria => criteria.QuestionId == questionId)
                                        .Select(criteria => criteria.Answer)
                                        .FirstOrDefault()))
                        {
                            errors.Add("Required question's answer cannot be null.");
                            return;
                        }
                    }
                    var reviewAnswer = reviewAnswers.Where(ra => ra.QuestionId == questionId).FirstOrDefault();
                    if (reviewAnswer != null)
                    {
                        reviewAnswer.Answer = dto.Competencies.SelectMany(c => c.Criterias)
                            .Where(criteria => criteria.QuestionId == questionId)
                            .Select(criteria => criteria.Answer)
                            .FirstOrDefault() ?? "";
                        reviewAnswer.UpdatedBy = loggedInUserId;
                        reviewAnswer.UpdatedOn = DateTimeOffset.Now;
                        await _reviewAnswersRepository.Update(reviewAnswer);
                    }
                    continue;
                }
                await _reviewAnswersRepository.SaveChanges();
            }
        }

        private async Task SendReviewUpdatesEmail(List<string> emails, Domain.Entities.Reviews reviews, ReviewStatus reviewStatus, string url)
        {
            var frontEndUrl = _configuration["EmailSettings:FrontEndApplicationUrl"];
            var defaultUrl = frontEndUrl + "#/login";
            var redirectingUrl = frontEndUrl + url;
            var message = new Message(emails, "Review Notification", EmailContentHelper.GetEmailForReviewUpdates(reviews, reviewStatus, url == null ? defaultUrl : redirectingUrl), null);
            var emailMessage = _emailSender.BuildEmail(message);
            emailMessage.From.Add(new MailboxAddress("", _emailConfig.From));
            await _emailSender.SendTemplatedEmailAsync(emailMessage);
        }
        private async Task SendReviewEmail(List<string> emails, Domain.Entities.Reviews dto, ReviewStatus reviewStatus = ReviewStatus.Pending)
        {
            var message = new Message(emails, "Review Notification", EmailContentHelper.GetEmailForReviewInitiation(dto, reviewStatus), null);
            var emailMessage = _emailSender.BuildEmail(message);
            emailMessage.From.Add(new MailboxAddress("", _emailConfig.From));
            await _emailSender.SendTemplatedEmailAsync(emailMessage);
        }
        private async Task EmployeesReviewNotification(string message, Domain.Entities.Reviews review, int reviewId)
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
                        Title = "Employee review",
                        Message = message,
                        UserId = hrId,
                        NotificationType = Domain.Enum.NotificationType.Alert,
                        Source = Domain.Enum.NotificationSource.EmployeeReview,
                        SourceId = review.Id.ToString(),
                        RedirectionUrl = $"api/Reviews/review-id/{review.Id}",
                        CreatedBy = review.CreatedBy,
                        CreatedOn = DateTimeOffset.Now,
                    });
                }
                await _notificationRepository.AddRange(hrList);
                await _notificationRepository.SaveChanges();
            }
        }
    }
}

