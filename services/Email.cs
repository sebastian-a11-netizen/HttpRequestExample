using System.Net.Mail;

namespace Services
{
    public class EmailService
    {
        private readonly string email;
        private readonly string password;
        private const short port = 587; // Common SMTP port for TLS   

        public EmailService(string email, string password)
        {
            this.email = email;
            this.password = password;
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            using var client = new SmtpClient("smtp.gmail.com", port)
            {
                Credentials = new System.Net.NetworkCredential(email, password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(email),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
            };

            mailMessage.To.Add(to);
            await client.SendMailAsync(mailMessage);
        }
    }
}