namespace GymMangmentSystem.Settings
{
    // Bound from the "MailSettings" section (Options pattern).
    // Keep Password empty in appsettings.json and put the real app password in user-secrets:
    //   dotnet user-secrets set "MailSettings:Password" "abcd efgh ijkl mnop"
    public class MailSettings
    {
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string DisplayName { get; set; } = "Gym Management";
    }
}
