using GymMangmentSystem.Helpers;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GymMangmentSystem.Services.Classes
{
    public class MailService : IMailService
    {
        private readonly MailSettings _settings;
        private readonly ILogger<MailService> _logger;

        public MailService(IOptions<MailSettings> options, ILogger<MailService> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(Email email, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_settings.Email) || string.IsNullOrWhiteSpace(_settings.Password))
            {
                _logger.LogWarning("MailSettings are not configured — email to {To} was not sent.", email.To);
                return false;
            }

            // 1. Build the letter (MimeMessage)
            var mail = new MimeMessage { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };

            // 2. Hand it to the postman (SmtpClient) — port 587 + StartTls
            using var smtp = new SmtpClient();
            try
            {
                await smtp.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls, ct);
                await smtp.AuthenticateAsync(_settings.Email, _settings.Password, ct);
                await smtp.SendAsync(mail, ct);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To}", email.To);
                return false;
            }
            finally
            {
                if (smtp.IsConnected)
                    await smtp.DisconnectAsync(true, CancellationToken.None);
            }
        }
    }
}
