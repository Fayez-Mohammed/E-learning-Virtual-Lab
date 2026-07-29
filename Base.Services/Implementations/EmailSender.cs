using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Base.Services.Implementations
{

   
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(IConfiguration config, ILogger<EmailSender> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            string? smtpHost = _config["Smtp:Host"];
            string? smtpPortStr = _config["Smtp:Port"];
            string? smtpUsername = _config["Smtp:Username"];
            string? smtpPassword = _config["Smtp:Password"];
            string? fromEmail = _config["Smtp:FromEmail"];
            string? fromName = "MyApp Support";

            if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpPortStr) ||
                string.IsNullOrEmpty(smtpUsername) || string.IsNullOrEmpty(smtpPassword) ||
                string.IsNullOrEmpty(fromEmail))
            {
                _logger.LogError("SMTP configuration is missing or incomplete. Cannot send email to {Email}.", email);
                throw new InvalidOperationException("SMTP configuration is invalid.");
            }

            if (!int.TryParse(smtpPortStr, out int smtpPort))
            {
                _logger.LogError("SMTP port configuration is not a valid integer: {Port}.", smtpPortStr);
                throw new InvalidOperationException("SMTP port configuration is invalid.");
            }


            try
            {
                using var smtpClient = new SmtpClient(smtpHost)
                {
                    Port = smtpPort,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Timeout = 10000 
                };

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(email);

                await smtpClient.SendMailAsync(mailMessage);

                _logger.LogInformation("Successfully sent email to {Email} with subject: {Subject}.", email, subject);
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, "SMTP Error when sending email to {Email}. Status Code: {Status}.", email, ex.StatusCode);
                throw; 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "General error when sending email to {Email}.", email);
                throw;
            }
        }
    }
}
