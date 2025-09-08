using Microsoft.AspNetCore.Identity.UI.Services;
using System.Diagnostics;

namespace ExpensesProjectReimplementation.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            Debug.WriteLine("=== EMAIL SIMULATION ===");
            Debug.WriteLine($"To: {email}");
            Debug.WriteLine($"Subject: {subject}");
            Debug.WriteLine($"Body: {htmlMessage}");
            Debug.WriteLine("============================");
            return Task.CompletedTask;
        }
    }
}
