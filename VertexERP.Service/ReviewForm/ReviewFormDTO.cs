using System.ComponentModel.DataAnnotations;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.ReviewForm
{
    public class ReviewFormCreationDTO
    {
        public int? Id { get; set; }
        public required string Name { get; set; }
        public List<CompetenciesDTO> Competencies { get; set; }
    }
    public class CompetenciesDTO
    {
        public required string CompetencyName { get; set; }
        public List<CriteriasDTO> Criterias { get; set; }
    }
    public class CriteriasDTO
    {
        public required string Question { get; set; }
        public required int Order { get; set; }
        public required CriteriaType QuestionType { get; set; }
        public int? StartingScore { get; set; }
        public decimal? Interval { get; set; }
        public int? EndingScore { get; set; }
        public bool ForSupervisor { get; set; } = false;
        public bool IsRequired { get; set; } = false;
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (QuestionType == CriteriaType.Linear)
            {
                if (!Interval.HasValue)
                {
                    yield return new ValidationResult("Interval is required for Linear ReviewFormType.",
                        new[] { nameof(Interval) });
                }
                if (!EndingScore.HasValue)
                {
                    yield return new ValidationResult("EndingScore is required for Linear ReviewFormType.",
                        new[] { nameof(EndingScore) });
                }
                if (!StartingScore.HasValue)
                {
                    yield return new ValidationResult("StartingScore is required for Linear ReviewFormType.",
                        new[] { nameof(EndingScore) });
                }
            }
        }
    }
    public class FormDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly? CreatedOn { get; set; }
        public DateOnly? UpdatedOn { get; set; }
    }
}
