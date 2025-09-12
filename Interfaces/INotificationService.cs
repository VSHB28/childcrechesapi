  namespace ChildApp_BRD.Interfaces;

public interface IEmailService
{
    Task<bool> SendOtpEmailAsync(string email, string otp, string username);
    Task<bool> SendWelcomeEmailAsync(string email, string username);
}

public interface ISmsService
{
    Task<bool> SendOtpSmsAsync(string phoneNumber, string otp, string username);
}
