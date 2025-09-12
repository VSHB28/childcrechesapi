using ChildApp_BRD.DTOs;

namespace ChildApp_BRD.Interfaces;

public interface IRegistrationService
{
    Task<ApiResponseDto<InitialRegistrationResponseDto>> InitiateRegistrationAsync(InitialRegistrationDto registrationDto);
    Task<ApiResponseDto<OtpValidationResponseDto>> ValidateOtpAsync(ValidateOtpDto validateOtpDto);
    Task<ApiResponseDto<UserDto>> CompleteRegistrationAsync(CompleteRegistrationDto completeRegistrationDto);
    Task<ApiResponseDto<RegistrationStatusDto>> GetRegistrationStatusAsync(string email);
    Task<ApiResponseDto<bool>> ResendOtpAsync(string email, string otpMethod);
    Task<ApiResponseDto<bool>> CancelRegistrationAsync(string email);
}
