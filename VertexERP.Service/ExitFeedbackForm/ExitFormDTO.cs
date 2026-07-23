namespace VertexERP.Service.ExitFeedbackForm
{
    public class CreateExitFormDTO
    {
        public required string Question { get; set; }
    }
    public class ViewExitFormDTO
    {
        public int QuestionId { get; set; }
        public string Question { get; set; }
    }
    public class FillExitFormDTO
    {
        public int QuestionId { get; set; }
        public required string Answer { get; set; }
    }

    public class FilledFeedbackDTO
    {
        public string? Question { get; set; }
        public string? Answer { get; set; }
    }
}
