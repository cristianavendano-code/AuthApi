namespace AuthApi.Interfaces
{
    public interface IEmailService
    {
        Task SendActivationEmailAsync(string toEmail, string fullName, string activationCode);
    }
}
