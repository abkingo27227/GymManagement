namespace GymManagement.Models
{
    using Microsoft.AspNetCore.Identity.UI.Services;
    using System.Net;
    using System.Net.Mail;
    using System.Threading.Tasks;

    public class SmtpEmailSender : IEmailSender
    {
        private readonly string _server;
        private readonly int _port;
        private readonly string _senderEmail;
        private readonly string _senderName;
        private readonly string _username;
        private readonly string _password;

        public SmtpEmailSender(IConfiguration configuration)
        {
            var smtpSettings = configuration.GetSection("SmtpSettings");
            _server = smtpSettings["Server"];
            _port = int.Parse(smtpSettings["Port"]);
            _senderEmail = smtpSettings["SenderEmail"];
            _senderName = smtpSettings["SenderName"];
            _username = smtpSettings["Username"];
            _password = smtpSettings["Password"];
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            using (var client = new SmtpClient(_server, _port))
            {
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(_username, _password);

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_senderEmail, _senderName),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(email);

                await client.SendMailAsync(mailMessage);
            }
        }
    }
}
