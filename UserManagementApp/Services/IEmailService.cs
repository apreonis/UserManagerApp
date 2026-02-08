using System.Threading.Tasks;

namespace UserManagementApp.Services
{
    public interface IEmailService
    {
        Task SendVerificationEmailAsync(string email, string verificationLink);
    }
}