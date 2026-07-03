using System.Threading.Tasks;

namespace UserRoles.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
    }
}
