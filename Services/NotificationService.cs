using ChildCreches.Interfaces;

namespace ChildCreches.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly IConfiguration _configuration;

    public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<bool> SendOtpEmailAsync(string email, string otp, string UserName)
    {
        try
        {
            // In development, just log the OTP instead of actually sending email
            _logger.LogInformation("=== DEVELOPMENT MODE - OTP EMAIL ===");
            _logger.LogInformation("To: {Email}", email);
            _logger.LogInformation("UserName: {UserName}", UserName);
            _logger.LogInformation("OTP: {Otp}", otp);
            _logger.LogInformation("Subject: Your Registration OTP");
            _logger.LogInformation("Message: Hi {UserName}, your OTP for registration is: {Otp}. This OTP will expire in 10 minutes.", UserName, otp);
            _logger.LogInformation("=====================================");

            // Simulate email sending delay
            await Task.Delay(100);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send OTP email to {Email}", email);
            return false;
        }
    }

    public async Task<bool> SendWelcomeEmailAsync(string email, string UserName)
    {
        try
        {
            // In development, just log the welcome email
            _logger.LogInformation("=== DEVELOPMENT MODE - WELCOME EMAIL ===");
            _logger.LogInformation("To: {Email}", email);
            _logger.LogInformation("UserName: {UserName}", UserName);
            _logger.LogInformation("Subject: Welcome to ChildApp!");
            _logger.LogInformation("Message: Welcome {UserName}! Your registration has been completed successfully.", UserName);
            _logger.LogInformation("=========================================");

            // Simulate email sending delay
            await Task.Delay(100);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send welcome email to {Email}", email);
            return false;
        }
    }
}

public class SmsService : ISmsService
{
    private readonly ILogger<SmsService> _logger;
    private readonly IConfiguration _configuration;

    public SmsService(ILogger<SmsService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<bool> SendOtpSmsAsync(string phoneNumber, string otp, string UserName)
    {
        try
        {
            // In development, just log the SMS instead of actually sending
            _logger.LogInformation("=== DEVELOPMENT MODE - OTP SMS ===");
            _logger.LogInformation("To: {PhoneNumber}", phoneNumber);
            _logger.LogInformation("UserName: {UserName}", UserName);
            _logger.LogInformation("OTP: {Otp}", otp);
            _logger.LogInformation("Message: Hi {UserName}, your OTP for registration is: {Otp}. This OTP will expire in 10 minutes.", UserName, otp);
            _logger.LogInformation("===================================");

            // Simulate SMS sending delay
            await Task.Delay(100);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send OTP SMS to {PhoneNumber}", phoneNumber);
            return false;
        }
    }
}
