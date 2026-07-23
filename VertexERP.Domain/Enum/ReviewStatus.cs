namespace VertexERP.Domain.Enum
{
    public enum ReviewStatus
    {
        [DisplayString("Pending")]
        Pending = 0,
        [DisplayString("Form Sent To Employee")]
        FormSentToEmployee = 1,
        [DisplayString("Form Sent To Supervisor")]
        FormSentToSupervisor = 2,
        [DisplayString("Form Received")]
        FormReceived = 3,
        [DisplayString("Meeting Scheduled")]
        MeetingScheduled = 4,
        [DisplayString("Reviewed")]
        Reviewed = 5
    }
    public enum CriteriaType
    {
        Paragraph = 1,
        Linear = 2
    }

    public enum FormSaveStatus
    {
        Save = 1,
        Draft = 2
    }
}
