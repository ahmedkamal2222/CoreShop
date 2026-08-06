using CoreShop.Application.Interfaces.Identity;
using CoreShop.Application.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace CoreShop.Infrastructure.Identity
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public Task SendEmailConfirmationAsync(string toEmail, string confirmationLink)
        {
            var body = $"<p>Welcome to CoreShop! Please confirm your email by clicking the link below:</p>" +
                       $"<p><a href=\"{confirmationLink}\">Confirm my email</a></p>";

            return SendAsync(toEmail, "Confirm your CoreShop account", body);
        }

        public Task SendPasswordResetAsync(string toEmail, string resetLink)
        {
            var body = $"<p>We received a request to reset your password.</p>" +
                       $"<p><a href=\"{resetLink}\">Reset your password</a></p>" +
                       $"<p>If you didn't request this, you can safely ignore this email.</p>";

            return SendAsync(toEmail, "Reset your CoreShop password", body);
        }

        private async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

            try
            {
                using var client = new SmtpClient();
                await client.ConnectAsync(_settings.Host, _settings.Port,
                    _settings.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None);
                await client.AuthenticateAsync(_settings.Username, _settings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Don't let email delivery failures break registration/reset flows.
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
            }
        }
    }
}
