using ChildCreches.DTOs;

namespace ChildCreches.Interfaces;

public interface IRegistrationService
{
    Task<ApiResponseDto<InitialRegistrationResponseDto>> InitiateRegistrationAsync(InitialRegistrationDto registrationDto);
    Task<ApiResponseDto<UserDto>> ValidateAndCompleteRegistrationAsync(ValidateAndCompleteRegistrationDto validateAndCompleteDto);
    Task<ApiResponseDto<RegistrationStatusDto>> GetRegistrationStatusAsync(string email);
    Task<ApiResponseDto<bool>> ResendOtpAsync(string email, string otpMethod);
    Task<ApiResponseDto<bool>> CancelRegistrationAsync(string email);
}
