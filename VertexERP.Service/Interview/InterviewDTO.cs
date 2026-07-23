using System.ComponentModel.DataAnnotations;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.Interview
{
    public class InterviewDTO
    {
        public int? InterviewEvaluationId { get; set; }
        public int IntervieweeId { get; set; } // vacancyReferralID
        public List<InterviewCriteriaDTO> InterviewCriterias { get; set; }
        public string? Pros {  get; set; }
        public string? Cons {  get; set; }
        public string? Remarks { get; set; }
        public bool IsAccepted { get; set; }
    }

    public class InterviewCriteriaDTO
    {
        public InterviewScoreCriteria Id { get; set; }
        [Range(1, 10, ErrorMessage = "Score cannot be more than 10.")]
        public decimal Score { get; set; }
        public string? Remarks { get; set; }
    }

    public class InterviewEvaluationResponseDTO
    {
        public int InterviewId { get; set; }
        public int IntervieweeId { get; set; }
        public string IntervieweeName { get; set; }
        public int InterviewerId { get; set; }
        public string InterviewerName { get; set; }
        public List<InterviewCriteriaResponseDTO> InterviewCriterias { get; set; }
        public string? Pros { get; set; }
        public string? Cons { get; set; }
        public string? Remarks { get; set; }
        public InterviewStatus Status { get; set; }
    }
    public class InterviewCriteriaResponseDTO
    {
        public InterviewScoreCriteria Id { get; set; }
        public string Criteria { get; set; }
        public decimal Score { get; set; }
        public string? Remarks { get; set; }
    }

    public class InterviewCriteriaCategoryDTO
    {
        public InterviewScoreCriteria Id { get; set; }
        public string Criteria { get; set; }
    }

    public class InterviewEvaluationDTO
    {
        public int Id { get; set; }
        public int IntervieweeId { get; set; }
        public string IntervieweeName { get; set; }
        public int InterviewerId { get; set; }
        public string InterviewerName { get; set; }
        public string? Pros { get; set; }
        public string? Cons { get; set; }
        public string? Remarks { get; set; }
        public string Vacancy { get; set; }
        public string Status { get; set; } 
    }
}
