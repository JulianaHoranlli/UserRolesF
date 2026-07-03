using System.Threading.Tasks;

namespace UserRoles.Services
{
    public interface IFirestoreService
    {
        Task<bool> UserExistsAsync(string email);
    }
}