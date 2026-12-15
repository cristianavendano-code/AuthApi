using AuthApi.Interfaces;
using MimeKit;
using MailKit;
using MailKit.Net.Smtp;

namespace AuthApi.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendActivationEmailAsync(string toEmail, string fullName, string activationCode)
        {
            var smtpHost = _configuration["EmailSettings:Host"];
            if (string.IsNullOrWhiteSpace(smtpHost))
            {
                throw new InvalidOperationException("SMTP host configuration is missing.");
            }
            var smtpPort = int.Parse(_configuration["EmailSettings:Port"] ?? "1025");
            var fromEmail = _configuration["EmailSettings:SenderEmail"];
            var nameSender = _configuration["EmailSettings:SenderName"];

            if (string.IsNullOrWhiteSpace(fromEmail))
            {
                throw new InvalidOperationException("Sender email configuration is missing.");
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(nameSender, fromEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = "Account Activation Code";

            var activationUrl = _configuration["Mailing:ActivationUrl"];

            message.Body = new BodyBuilder
            {
                HtmlBody = $@"
                <div style=""font-family: Arial, sans-serif; max-width: 520px; margin: 0 auto;"">
                    <h3>Hello {fullName},</h3>
                    <p>Thank you for registering. Use this activation code to activate your account:</p>
                    <h2 style=""letter-spacing: 4px; background: #f4f4f5; padding: 12px 16px; display: inline-block; border-radius: 6px;"">
                        {activationCode}
                    </h2>
                    <p style=""margin-top: 20px;"">
                        <a href=""{activationUrl}""
                           style=""display: inline-block; padding: 10px 20px; background-color: #2563eb; color: #ffffff; text-decoration: none; border-radius: 6px; font-weight: bold;"">
                            Activate your account
                        </a>
                    </p>
                    <p style=""font-size: 12px; color: #6b7280;"">
                        If the button doesn't work, open this link: {activationUrl}
                    </p>
                </div>"
            }.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(host: smtpHost, port: smtpPort, options: MailKit.Security.SecureSocketOptions.None);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        
    }
}
