using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.Reviews
{
    public class ReviewsDTO
    {
        public required string Type { get; set; }
        public required int EmployeeId { get; set; }
    }
    public class ReviewsResponse
    {
        public int Id { get; set; }
        public decimal TotalScore { get; set; } = 0;
        public decimal AvgScoreSelf { get; set; } = 0;
        public decimal AvgScoreSupervisor { get; set; } = 0;
        public required string Type { get; set; }
        [JsonIgnore]
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        [JsonIgnore]
        public int SupervisorId { get; set; }
        public string SupervisorName { get; set; }
        [JsonIgnore]
        public int HRId { get; set; }
        public string HRName { get; set; }
        public string Status { get; set; }
        public DateOnly? ReviewDate { get; set; }
        public DateOnly? ReviewInitiatedDate { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public DateOnly? MeetingDate { get; set; }
        public int? FormId { get; set; }
        public string? FormName { get; set; }

    }
    public class PagedReviewResponse
    {
        public int OngoingCount { get; set; }
        public int CompletedCount { get; set; }
        public List<ReviewsResponse>? Reviews { get; set; }
    }
    public class ReviewQuestionsDTO
    {
        public required string FormLabel { get; set; }
        public List<CompetencyDTO> Competencies { get; set; }

    }
    public class CompetencyDTO
    {
        public int CompetencyId { get; set; }
        public required string CompetencyName { get; set; }
        public List<CriteriaDTO> Questions { get; set; }
        
    }
    public class CriteriaDTO
    {
        public int QuestionId { get; set; }
        public string Name { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? StartingScore { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? EndingScore { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? Interval { get; set; }
        public string QuestionType { get; set; }
        public int Order { get; set; }
        public bool IsRequired { get; set; }
    }

    public class EmployeeReviewDTO
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public DateOnly ReviewDate { get; set; }
        public int? ReviewId { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class EmployeeReviewCriteriaDTO
    {
        public List<EmployeeCompentencyDTO> Competencies { get; set; }
    }
    public class EmployeeCompentencyDTO
    {
        public int CompetencyId { get; set; }
        public List<EmployeeCriteriaDTO> Criterias { get; set; }

    }

    public class EmployeeCriteriaDTO
    {
        public required int QuestionId { get; set; }
        public required CriteriaType QuestionType { get; set; }
        public string? Answer { get; set; }
    }

    public class ReviewHistoryDTO
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateOnly? JoinedDate { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<ReviewDetailsDTO>? ReviewHistory { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<ReviewDetailsDTO>? OnGoingReview { get; set; }
    }
    public class ReviewDetailsDTO
    {
        public int ReviewId { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? FormId { get; set; }
        public string? FormName { get; set; }
        public DateOnly? ReviewDate { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateOnly? ReviewStartDate { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateOnly? ReviewEndDate { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateOnly? SubmittedOn { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateOnly? CompletedDate { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateOnly? LastUpdated { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? FinalRating { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Status { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateOnly? Deadline { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateOnly? ReceivedOn { get; set; }
        [JsonIgnore]
        public ReviewStatus ReviewStatus { get; set; }
    }

    public class TeamReviewHistoryDTO : ReviewDetailsDTO
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateOnly? JoinedDate { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<ReviewDetailsDTO>? ReviewHistory { get; set; }

    }

    public class ReviewHeaderDTO
    {
        public int ReviewId { get; set; }
        public int? FormId { get; set; }
        public int? FormName { get; set; }
        public int EmployeeId { get; set; }
        public int EmployeeName { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public DateOnly ReviewStartDate { get; set; }
        public DateOnly ReviewEndDate { get; set; }
        public DateOnly? ReceivedDate { get; set; }
        public DateOnly? SubmittedDate { get; set; }
        public DateOnly? SubmissionDate { get; set; }
    }

}
