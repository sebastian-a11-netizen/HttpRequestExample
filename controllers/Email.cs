using Services;

namespace Controllers
{
    public class EmailController
    {
        private readonly EmailService emailService;

        public EmailController(EmailService emailService)
        {
            this.emailService = emailService;
        }

        public void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                throw new ArgumentException("Invalid email address.");
            }
        }

        public async Task SendWelcomeEmailAsync(string to, string userName)
        {
            ValidateEmail(to);

            var subject = "Welcome to the Chatbot!";
            var body = $"<h1>Hello {userName}!</h1><p>Thank you for joining our Chatbot service.</p>";
            await emailService.SendAsync(to, subject, body);
        }
        
    }
}