using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace GymManagement.Models
{
    public class EmailSender : IEmailSender
    {
        private readonly string _sendGridKey;
        private readonly ILogger<EmailSender> _logger;
        private readonly bool _isEmailSendingEnabled;

        public EmailSender(IConfiguration configuration, ILogger<EmailSender> logger)
        {
            _sendGridKey = configuration["SendGrid:ApiKey"];
            _logger = logger;
            // Enable/disable email sending via config, default to true
            _isEmailSendingEnabled = configuration.GetValue<bool>("SendGrid:EnableEmailSending", true);
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Skip sending if disabled via config
            if (!_isEmailSendingEnabled)
            {
                _logger.LogWarning("Email sending is disabled. Skipping email to {Email}.", email);
                return;
            }

            // Validate inputs
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(htmlMessage))
            {
                _logger.LogError("Invalid email parameters: Email, subject, or message is empty. Email to {Email} not sent.", email);
                return;
            }

            // Check for API key
            if (string.IsNullOrEmpty(_sendGridKey))
            {
                _logger.LogError("SendGrid API key is missing or invalid. Email to {Email} not sent.", email);
                return;
            }

            // Configure the email message
            var client = new SendGridClient(_sendGridKey);
            var msg = new SendGridMessage
            {
                From = new EmailAddress("no-reply@yourdomain.com", "Your Gym Management"),
                Subject = subject,
                PlainTextContent = StripHtml(htmlMessage), // Generate plaintext from HTML
                HtmlContent = htmlMessage
            };
            msg.AddTo(new EmailAddress(email));

            try
            {
                _logger.LogInformation("Attempting to send email to {Email}.", email);
                var response = await client.SendEmailAsync(msg);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Email sent successfully to {Email}.", email);
                }
                else
                {
                    var errorResponse = await response.Body.ReadAsStringAsync();
                    _logger.LogError("Failed to send email to {Email}. Status: {StatusCode}, Response: {ErrorResponse}",
                        email, response.StatusCode, errorResponse);
                }
            }
            catch (SocketException ex)
            {
                _logger.LogError(ex, "Network error (DNS or connectivity issue) while sending email to {Email}. Host: {Host}",
                    email, "api.sendgrid.com");
                // Email sending fails gracefully; no re-throw
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while sending email to {Email}.", email);
                // Email sending fails gracefully; no re-throw
            }
        }

        // Helper method to strip HTML tags for plaintext content
        private string StripHtml(string html)
        {
            if (string.IsNullOrEmpty(html)) return html;
            return System.Text.RegularExpressions.Regex.Replace(html, "<[^>]+>", "").Trim();
        }
    }
}