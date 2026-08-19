using Microsoft.AspNetCore.Identity.UI.Services;

namespace Mohandsen.Services
{
    public class DevelopmentEmailSender : IEmailSender
    {
        private readonly ILogger<DevelopmentEmailSender> _logger;

        public DevelopmentEmailSender(ILogger<DevelopmentEmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            _logger.LogInformation("Development email to {Email}. Subject: {Subject}. Body: {Body}", email, subject, htmlMessage);
            return Task.CompletedTask;
        }
    }
}
