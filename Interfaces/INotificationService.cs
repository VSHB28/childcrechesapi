  namespace ChildApp_BRD.Interfaces;

public interface IEmailService
{
    Task<bool> SendOtpEmailAsync(string email, string otp, string UserName);
    Task<bool> SendWelcomeEmailAsync(string email, string UserName);
}

public interface ISmsService
{
    Task<bool> SendOtpSmsAsync(string phoneNumber, string otp, string UserName);
}
