using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace EmployeeHub.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Implements email sending logic here (e.g., SMTP, SendGrid, etc.)
            Console.WriteLine($"Sending email to {email} with subject '{subject}'");
            return Task.CompletedTask;
        }
    }
}
