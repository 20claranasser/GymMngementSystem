using GymMangmentSystem.Helpers;

namespace GymMangmentSystem.Services.Interface
{
    public interface IMailService
    {
        // Returns true when the SMTP server accepted the message
        Task<bool> SendEmailAsync(Email email, CancellationToken ct = default);
    }
}
