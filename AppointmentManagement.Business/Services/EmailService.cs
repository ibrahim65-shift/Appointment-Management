using AppointmentManagement.Business.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace AppointmentManagement.Business.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
        {
            try
            {
                var smtpServer = _configuration["EmailSettings:Server"];
                var port = int.Parse(_configuration["EmailSettings:Port"] ?? "587");
                var senderEmail = _configuration["EmailSettings:SenderEmail"];
                var username = _configuration["EmailSettings:Username"]; // جلب الـ Username المستقل
                var password = _configuration["EmailSettings:Password"];

                using var message = new MailMessage(senderEmail!, toEmail, subject, body) { IsBodyHtml = true };
                using var client = new SmtpClient(smtpServer, port)
                {
                    // استخدام الـ Username الصحيح الخاص بـ Mailtrap بدلاً من الـ senderEmail
                    Credentials = new NetworkCredential(username, password),
                    EnableSsl = true
                };

                // دعم إلغاء العملية بشكل غير متزامن
                using (cancellationToken.Register(() => client.SendAsyncCancel()))
                {
                    await client.SendMailAsync(message);
                }

                _logger.LogInformation("Email successfully sent to {Email}", toEmail);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
                return false;
            }
        }
    }
}