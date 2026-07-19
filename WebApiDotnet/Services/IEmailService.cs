using System.Threading.Tasks;

namespace WebApiDotnet.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
    }
}
