using Microsoft.Extensions.Hosting;
using MimeKit;
using System.IO;
using System.Net.Mail;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace VertexERP.Service.EmailService
{
    public class EmailSender : IEmailSender
    {
        private readonly EmailConfiguration _emailConfig;
        private readonly IHostingEnvironment _hostingEnvironment;

        public EmailSender(EmailConfiguration emailConfig, IHostingEnvironment hostingEnvironment)
        {
            _emailConfig = emailConfig;
            _hostingEnvironment = hostingEnvironment;
        }
        public async Task SendEmailAsync(Message message)
        {
            var emailMessage = CreateEmailMessage(message);
            await SendAsync(emailMessage);
        }

        private MimeMessage CreateEmailMessage(Message message)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress("email", _emailConfig.From));
            emailMessage.To.AddRange(message.To);
            emailMessage.Subject = message.Subject;
            var bodyBuilder = new BodyBuilder() { HtmlBody = message.Content };

            if (message.Attachments != null && message.Attachments.Any())
            {
                byte[] fileBytes;
                foreach (var attachment in message.Attachments)
                {
                    using (var ms = new MemoryStream())
                    {
                        attachment.CopyTo(ms);
                        fileBytes = ms.ToArray();
                    }
                    bodyBuilder.Attachments.Add(attachment.FileName, fileBytes, ContentType.Parse(attachment.ContentType));
                }
            }
            emailMessage.Body = bodyBuilder.ToMessageBody();
            return emailMessage;
        }
        public async Task SendTemplatedEmailAsync(MimeMessage emailMessage)
        {
            await SendAsync(emailMessage);
        }

        private void Send(MimeMessage mailMessage)
        {
            using (var client = new SmtpClient())
            {
                try
                {
                    client.Connect(_emailConfig.SmtpServer, _emailConfig.Port, true);
                    client.AuthenticationMechanisms.Remove("XOAUTH2");
                    client.Authenticate(_emailConfig.UserName, _emailConfig.Password);
                    client.Send(mailMessage);
                }
                catch
                {
                    throw;
                }
                finally
                {
                    client.Disconnect(true);
                    client.Dispose();
                }
            }
        }

        private async Task SendAsync(MimeMessage mailMessage)
        {
            using (var client = new SmtpClient())
            {
                try
                {
                    await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.Port);
                    client.AuthenticationMechanisms.Remove("XOAUTH2");
                    await client.AuthenticateAsync(_emailConfig.UserName, _emailConfig.Password);
                    await client.SendAsync(mailMessage);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    await client.DisconnectAsync(true);
                    client.Dispose();
                }
            }
        }
        public MimeMessage BuildEmail(Message message)
        {
            var emailMessage = new MimeMessage();
            var bodyBuilder = new BodyBuilder();
            foreach (var recipient in message.To)
            {
                emailMessage.Bcc.Add(recipient);
            }
            emailMessage.Subject = message.Subject;
            bodyBuilder.HtmlBody = message.Content;
            var logoPath = "wwwroot/logo/logo.png";
            var logoImage = bodyBuilder.LinkedResources.Add(logoPath);
            logoImage.ContentId = "logo";
            var logoDirectory = Path.Combine(_hostingEnvironment.ContentRootPath, "wwwroot", "logo");
            if (message.Attachments != null) 
            { 
                foreach (var attachment in message.Attachments)
                {
                    var stream = attachment.OpenReadStream();
                    bodyBuilder.Attachments.Add(attachment.FileName, stream);
                }
            }
            emailMessage.Body = bodyBuilder.ToMessageBody();
            return emailMessage;
        }
        public MimeMessage BuildEmailForVendor(MessageVendor message)
        {
            var emailMessage = new MimeMessage();
            var bodyBuilder = new BodyBuilder();
            foreach (var recipient in message.To)
            {
                emailMessage.Bcc.Add(recipient);
            }
            emailMessage.Subject = message.Subject;
            bodyBuilder.HtmlBody = message.Content;
            if (message.Attachments != null)
            {
                foreach (var attachment in message.Attachments)
                {
                    bodyBuilder.Attachments.Add(attachment);
                }
            }
            emailMessage.Body = bodyBuilder.ToMessageBody();
            return emailMessage;
        }
    }
}

