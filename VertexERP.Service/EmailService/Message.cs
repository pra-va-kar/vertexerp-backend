using Microsoft.AspNetCore.Http;
using MimeKit;

namespace VertexERP.Service.EmailService
{
    public class Message
    {
        public List<MailboxAddress> To { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public List<IFormFile> Attachments { get; set; }
        public Message(IEnumerable<string> to, string subject, string content, List<IFormFile> attachments)
        {
            To = new List<MailboxAddress>();
            To.AddRange(to.Select(x => new MailboxAddress("", x)));
            Subject = subject;
            Content = content;
            Attachments = attachments;
        }
    }
    public class MessageVendor
    {
        public List<MailboxAddress> To { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }
        public List<string> Attachments { get; set; }
        public MessageVendor(IEnumerable<string> to, string subject, string content, List<string> attachments)
        {
            To = new List<MailboxAddress>();
            To.AddRange(to.Select(x => new MailboxAddress("", x)));
            Subject = subject;
            Content = content;
            Attachments = attachments;
        }
    }
}
