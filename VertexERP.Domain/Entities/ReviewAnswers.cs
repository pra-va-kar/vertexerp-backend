using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class ReviewAnswers : EntityBase
    {
        public required string Answer { get; set; }
        [ForeignKey(nameof(ReviewQuestions))]
        public int QuestionId { get; set; }
        [ForeignKey(nameof(Employee))]
        public int AnswerById { get; set; }
        [ForeignKey(nameof(Reviews))]
        public int ReviewId { get; set; }

        public virtual Employee Employee { get; set; }
        public virtual ReviewQuestions ReviewQuestions { get;set;}
        public virtual Reviews Reviews { get; set; }

    }
}