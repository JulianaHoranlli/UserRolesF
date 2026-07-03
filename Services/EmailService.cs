using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using UserRoles.Models;

namespace UserRoles.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            using var client = new SmtpClient(_settings.SmtpServer, _settings.Port)
            {
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = true
            };

            var mail = new MailMessage(_settings.From, to, subject, body) { IsBodyHtml = true };
            await client.SendMailAsync(mail);
        }
    }
}
