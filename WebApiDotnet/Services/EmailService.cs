using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using WebApiDotnet.Models;

namespace WebApiDotnet.Services
{
    public class EmailService : IEmailService
    {
        private readonly Context _context;
        private readonly ILogger<EmailService> _logger;

        public EmailService(Context context, ILogger<EmailService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            // For demo: create a Notification in DB and log the content
            var user = _context.Users.FirstOrDefault(u => u.Email == to);
            if (user != null)
            {
                var note = new Notification
                {
                    UserId = user.Id,
                    Title = subject,
                    Message = body
                };
                _context.Notifications.Add(note);
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("SendEmailAsync to {to}: {subject}\n{body}", to, subject, body);
        }
    }
}
