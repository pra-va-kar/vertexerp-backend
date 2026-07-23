using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.Reviews
{
    public class EmployeeReviewResponseDTO
    {
        public int ReviewId { get; set; }
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateOnly? JoiningDate { get; set; }
        public string Departmnet { get; set; }
        public string Designation { get; set; }
        public string ReviewType { get; set; }
        public DateOnly? ReviewDate { get; set; }
        public DateOnly? ReviewStartDate { get; set; }
        public DateOnly? ReviewEndDate { get; set; }
        public DateOnly? ReceivedDate { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateOnly? SubmissionDate { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public DateOnly? SubmittedDate { get; set; }
        public string? SupervisorName { get; set; }
        public int? FormId { get; set; }
        public string? FormName { get; set; }
        public string Status { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? FormSaveStatus { get; set; }
        public List<EmployeeCompentencyResponseDTO>? Competencies { get; set; }
        public decimal? TotalSelfScore { get; set; }
        public decimal? AverageSelfScore { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? TotalSupervisorScore { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? AverageSupervisorScore { get; set; }
        public decimal? TotalEmployeeQuestionScore { get; set; }
        public decimal? TotalSupervisorQuestionScore { get; set; }
    }
    public class EmployeeCompentencyResponseDTO
    {
        public int CompetencyId { get; set; }
        public string CompetencyName { get; set; }
        public List<EmployeeQuestionResponseDTO> Questions { get; set; }
        public decimal? AvgQuestionSelfScore { get; set; }
        [DisplayFormat(DataFormatString = "{0:F2}")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? AvgQuestionSupervisorScore { get; set; }
    }

    public class EmployeeQuestionResponseDTO
    {
        public int QuestionId { get; set; }
        public string? Name { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? StartingScore { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? EndingScore { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? Interval { get; set; }
        public string? QuestionType { get; set; }
        public int Order { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Answer { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? SupervisorAnswer { get; set; }

    }
}
