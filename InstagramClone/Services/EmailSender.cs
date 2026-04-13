using System.Net;
using System.Net.Mail;

namespace InstagramClone.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _config;

        public EmailSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            var fromEmail = _config["Email:From"];
            var password = _config["Email:Password"];

            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(fromEmail, password),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(fromEmail!),
                Subject = subject,
                Body = message,
                IsBodyHtml = true
            };

            mail.To.Add(email);
            await client.SendMailAsync(mail);
        }
    }
}
