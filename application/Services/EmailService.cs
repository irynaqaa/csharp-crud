using System.Threading.Tasks;

namespace MyApp.Services
{
    public class EmailService
    {
        public Task SendEmailAsync(string email, string subject, string message)
        {
            // Implement email sending logic here
            return Task.CompletedTask;
        }
    }
}