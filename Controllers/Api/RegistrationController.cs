using Microsoft.AspNetCore.Mvc;
using ChildApp_BRD.DTOs;
using ChildApp_BRD.Interfaces;

namespace ChildApp_BRD.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class RegistrationController : ControllerBase
{
    private readonly IRegistrationService _registrationService;
    private readonly ILogger<RegistrationController> _logger;

    public RegistrationController(IRegistrationService registrationService, ILogger<RegistrationController> logger)
    {
        _registrationService = registrationService;
        _logger = logger;
    }

    /// <summary>
    /// Step 1: Initiate registration process with email/phone and send OTP
    /// </summary>
    /// <param name="registrationDto">Initial registration data</param>
    /// <returns>Registration initiation response</returns>
    [HttpPost("initiate")]
    public async Task<ActionResult<ApiResponseDto<InitialRegistrationResponseDto>>> InitiateRegistration(InitialRegistrationDto registrationDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            var errorResponse = ApiResponseDto<InitialRegistrationResponseDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _registrationService.InitiateRegistrationAsync(registrationDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Step 2: Validate OTP sent to email or phone
    /// </summary>
    /// <param name="validateOtpDto">OTP validation data</param>
    /// <returns>OTP validation response</returns>
    [HttpPost("validate-otp")]
    public async Task<ActionResult<ApiResponseDto<OtpValidationResponseDto>>> ValidateOtp(ValidateOtpDto validateOtpDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            var errorResponse = ApiResponseDto<OtpValidationResponseDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _registrationService.ValidateOtpAsync(validateOtpDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Step 3: Complete registration with additional details after OTP validation
    /// </summary>
    /// <param name="completeRegistrationDto">Complete registration data</param>
    /// <returns>Created user</returns>
    [HttpPost("complete")]
    public async Task<ActionResult<ApiResponseDto<UserDto>>> CompleteRegistration(CompleteRegistrationDto completeRegistrationDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            var errorResponse = ApiResponseDto<UserDto>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _registrationService.CompleteRegistrationAsync(completeRegistrationDto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Get registration status for a given email
    /// </summary>
    /// <param name="email">Email address</param>
    /// <returns>Registration status</returns>
    [HttpGet("status/{email}")]
    public async Task<ActionResult<ApiResponseDto<RegistrationStatusDto>>> GetRegistrationStatus(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            var errorResponse = ApiResponseDto<RegistrationStatusDto>.ErrorResponse("Email is required");
            return BadRequest(errorResponse);
        }

        var result = await _registrationService.GetRegistrationStatusAsync(email);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Resend OTP to email or phone
    /// </summary>
    /// <param name="email">Email address</param>
    /// <param name="otpMethod">OTP method (email or sms)</param>
    /// <returns>Success status</returns>
    [HttpPost("resend-otp")]
    public async Task<ActionResult<ApiResponseDto<bool>>> ResendOtp([FromBody] ResendOtpDto resendOtpDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            var errorResponse = ApiResponseDto<bool>.ErrorResponse(errors);
            return BadRequest(errorResponse);
        }

        var result = await _registrationService.ResendOtpAsync(resendOtpDto.Email, resendOtpDto.OtpMethod);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Cancel pending registration
    /// </summary>
    /// <param name="email">Email address</param>
    /// <returns>Success status</returns>
    [HttpDelete("cancel/{email}")]
    public async Task<ActionResult<ApiResponseDto<bool>>> CancelRegistration(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            var errorResponse = ApiResponseDto<bool>.ErrorResponse("Email is required");
            return BadRequest(errorResponse);
        }

        var result = await _registrationService.CancelRegistrationAsync(email);
        return StatusCode(result.StatusCode, result);
    }
}

// Additional DTO for resend OTP
public class ResendOtpDto
{
    public string Email { get; set; } = string.Empty;
    public string OtpMethod { get; set; } = string.Empty; // "email" or "sms"
}
