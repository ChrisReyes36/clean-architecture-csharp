using Application.Contracts.Infrastructure;
using Application.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Infrastructure.Email
{
    public class EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger) : IEmailService
    {
        private readonly EmailSettings _emailSettings = emailSettings.Value;
        private readonly ILogger<EmailService> _logger = logger;

        public async Task<bool> SendEmail(Application.Models.Email email)
        {
            if (string.IsNullOrWhiteSpace(_emailSettings.ApiKey) || string.IsNullOrWhiteSpace(_emailSettings.FromAddress))
            {
                _logger.LogError("EmailSettings is incomplete. ApiKey empty: {ApiKeyEmpty}, FromAddress empty: {FromAddressEmpty}. Check user-secrets / configuration",
                    string.IsNullOrWhiteSpace(_emailSettings.ApiKey), string.IsNullOrWhiteSpace(_emailSettings.FromAddress));
                return false;
            }

            var client = new SendGridClient(_emailSettings.ApiKey);
            var subject = email.Subject;
            var to = new EmailAddress(email.To);
            var emailBody = email.Body;

            var from = new EmailAddress
            {
                Email = _emailSettings.FromAddress,
                Name = _emailSettings.FromName,
            };

            var sendGridMessage = MailHelper.CreateSingleEmail(from, to, subject, emailBody, emailBody);
            var response = await client.SendEmailAsync(sendGridMessage);

            if (response.StatusCode == System.Net.HttpStatusCode.Accepted || response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                _logger.LogInformation("Email sent to {To}", email.To);
                return true;
            }

            var body = await response.Body.ReadAsStringAsync();
            _logger.LogError("SendGrid rejected the email to {To}. Status: {StatusCode}. Response: {Body}", email.To, (int)response.StatusCode, body);
            return false;
        }
    }
}
