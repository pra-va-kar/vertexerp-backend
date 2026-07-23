using MimeKit;

namespace VertexERP.Service.EmailService
{
    public interface IEmailSender
    {
        Task SendEmailAsync(Message message);
        Task SendTemplatedEmailAsync(MimeMessage message);

        MimeMessage BuildEmail(Message message);
        MimeMessage BuildEmailForVendor(MessageVendor message);
        
    }
}
