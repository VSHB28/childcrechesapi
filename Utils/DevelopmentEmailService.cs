using Microsoft.Extensions.Options;

namespace ChildApp_BRD.Utils
{
    /// <summary>
    /// Development-only email service that logs emails instead of sending them
    /// </summary>
    public class DevelopmentEmailService : IEmailService
    {
        private readonly ILogger<DevelopmentEmailService> _logger;
        private readonly EmailSettings _emailSettings;

        public DevelopmentEmailService(ILogger<DevelopmentEmailService> logger, IOptions<EmailSettings> emailSettings)
        {
            _logger = logger;
            _emailSettings = emailSettings.Value;
        }

        public async Task<bool> SendOtpEmailAsync(string toEmail, int otp, string userName = "")
        {
            await Task.Delay(100); // Simulate async operation

            var greeting = !string.IsNullOrEmpty(userName) ? $"Dear {userName}" : "Dear User";
            
            _logger.LogInformation(
                "\n" +
                "================= DEVELOPMENT EMAIL =================\n" +
                "TO: {ToEmail}\n" +
                "FROM: {FromEmail}\n" +
                "SUBJECT: OTP Verification - ChildApp Registration\n" +
                "\n" +
                "{Greeting},\n" +
                "\n" +
                "Your OTP for ChildApp registration is: {OTP}\n" +
                "\n" +
                "This OTP is valid for 5 minutes only.\n" +
                "Do not share this OTP with anyone.\n" +
                "\n" +
                "Best regards,\n" +
                "ChildApp Team\n" +
                "====================================================\n",
                toEmail, _emailSettings.FromEmail, greeting, otp);

            return true;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            await Task.Delay(100); // Simulate async operation

            _logger.LogInformation(
                "\n" +
                "================= DEVELOPMENT EMAIL =================\n" +
                "TO: {ToEmail}\n" +
                "FROM: {FromEmail}\n" +
                "SUBJECT: {Subject}\n" +
                "IS_HTML: {IsHtml}\n" +
                "\n" +
                "BODY:\n" +
                "{Body}\n" +
                "====================================================\n",
                toEmail, _emailSettings.FromEmail, subject, isHtml, body);

            return true;
        }
    }
}
