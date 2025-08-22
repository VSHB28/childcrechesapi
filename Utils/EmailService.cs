using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace ChildApp_BRD.Utils
{
    public class EmailSettings
    {
        public string SmtpHost { get; set; } = string.Empty;
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; } = string.Empty;
        public string SmtpPassword { get; set; } = string.Empty;
        public bool EnableSsl { get; set; } = true;
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;
    }

    public interface IEmailService
    {
        Task<bool> SendOtpEmailAsync(string toEmail, int otp, string userName = "");
        Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true);
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task<bool> SendOtpEmailAsync(string toEmail, int otp, string userName = "")
        {
            try
            {
                var subject = "OTP Verification - ChildApp Registration";
                var body = GetOtpEmailTemplate(otp, userName);
                
                return await SendEmailAsync(toEmail, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending OTP email to {Email}", toEmail);
                return false;
            }
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            try
            {
                // Validate email settings
                if (string.IsNullOrEmpty(_emailSettings.SmtpHost) || 
                    string.IsNullOrEmpty(_emailSettings.FromEmail))
                {
                    _logger.LogWarning("Email settings not configured properly");
                    return false;
                }

                using var client = new SmtpClient(_emailSettings.SmtpHost, _emailSettings.SmtpPort);
                
                // Configure SMTP client
                client.EnableSsl = _emailSettings.EnableSsl;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);

                // Create email message
                using var message = new MailMessage();
                message.From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromName);
                message.To.Add(toEmail);
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = isHtml;

                // Send email
                await client.SendMailAsync(message);
                
                _logger.LogInformation("Email sent successfully to {Email}", toEmail);
                return true;
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, "SMTP error sending email to {Email}: {ErrorMessage}", toEmail, ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {Email}", toEmail);
                return false;
            }
        }

        private string GetOtpEmailTemplate(int otp, string userName)
        {
            var greeting = !string.IsNullOrEmpty(userName) ? $"Dear {userName}," : "Dear User,";
            
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>OTP Verification</title>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #007bff; color: white; text-align: center; padding: 20px; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f8f9fa; padding: 30px; border-radius: 0 0 5px 5px; }}
        .otp-box {{ background-color: #007bff; color: white; font-size: 32px; font-weight: bold; text-align: center; padding: 20px; margin: 20px 0; border-radius: 5px; letter-spacing: 5px; }}
        .warning {{ background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 15px; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>ChildApp Registration</h1>
        </div>
        <div class='content'>
            <p>{greeting}</p>
            
            <p>Thank you for registering with ChildApp. To complete your registration, please use the following One-Time Password (OTP):</p>
            
            <div class='otp-box'>{otp}</div>
            
            <div class='warning'>
                <strong>Important:</strong>
                <ul>
                    <li>This OTP is valid for <strong>5 minutes</strong> only</li>
                    <li>Do not share this OTP with anyone</li>
                    <li>If you didn't request this registration, please ignore this email</li>
                </ul>
            </div>
            
            <p>If you have any questions or need assistance, please contact our support team.</p>
            
            <p>Best regards,<br>
            ChildApp Team</p>
        </div>
        <div class='footer'>
            <p>This is an automated email. Please do not reply to this message.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}
