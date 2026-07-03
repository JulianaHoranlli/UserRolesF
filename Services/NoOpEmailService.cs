using System.Threading.Tasks;

namespace UserRoles.Services
{
    public class NoOpEmailService : IEmailService
    {
        public Task SendEmailAsync(string to, string subject, string body)
        {
            // Intentionally do nothing in development
            return Task.CompletedTask;
        }
    }
}
